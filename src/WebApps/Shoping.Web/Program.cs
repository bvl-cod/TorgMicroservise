
using Shopping.Web;
using Serilog;
using Elasticsearch.Net;
using System.Reflection;
using Serilog.Sinks.Elasticsearch;
using Polly;
using Microsoft.AspNetCore.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
using Shopping.Web.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using HealthChecks.UI.Client;
using System.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSerilog((context, configuration) =>
{
    configuration
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .WriteTo.Console()
        .WriteTo.Elasticsearch(
            new Serilog.Sinks.Elasticsearch.ElasticsearchSinkOptions(
                new Uri(builder.Configuration["ElasticConfiguration:Uri"]!)
            )
            {
                ModifyConnectionSettings = (x) =>
                    x.ApiKeyAuthentication(new ApiKeyAuthenticationCredentials(builder.Configuration["ElasticConfiguration:Api"]!)),
                IndexFormat = $"applog-{Assembly.GetExecutingAssembly().GetName().Name!.ToLower().Replace(".","-")}-{builder.Environment.EnvironmentName?.ToLower().Replace(".","-")}-logs-{DateTime.Now:yyyy-MM}",
                AutoRegisterTemplate = true,
                NumberOfShards =2,
                NumberOfReplicas = 1
            } 
        )
        .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
        .ReadFrom.Configuration(builder.Configuration)
        ;
});

// Add services to the container.
builder.Services.AddRazorPages();

//builder.Services.AddTransient<LoggingDelegatingHandler>(); // логирование для запросов
builder.Services.AddTransient<Common.Logging.LoggingDelegatingHandler>(); // логирование для запросов

builder.Services.AddRefitClient<ICatalogService>().ConfigureHttpClient(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiSettings:GatewayAddress"]!);
})
    .AddHttpMessageHandler<Common.Logging.LoggingDelegatingHandler>()
    .AddTransientHttpErrorPolicy(policy=>policy.WaitAndRetryAsync(3, _=>TimeSpan.FromSeconds(2))) // повтор 3 раза каждые 2 сек
    .AddTransientHttpErrorPolicy(policy=>policy.CircuitBreakerAsync(5, TimeSpan.FromSeconds(30))); // автоотключение при 5 ошибках на 30 сек

//.AddHttpMessageHandler<LoggingDelegatingHandler>();
builder.Services.AddRefitClient<IBasketService>().ConfigureHttpClient(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiSettings:GatewayAddress"]!);
})
    .AddPolicyHandler(ShoppingWebExtensions.GetRetryPolicy())
    .AddPolicyHandler(ShoppingWebExtensions.GetCircuitBreackerPolicy());
    
    //.AddTransientHttpErrorPolicy(policy=>policy.CircuitBreakerAsync(5, TimeSpan.FromSeconds(30))); // автоотключение при 5 ошибках на 30 сек

builder.Services.AddRefitClient<IOrderingService>().ConfigureHttpClient(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["ApiSettings:GatewayAddress"]!);
})
    .AddHttpMessageHandler<Common.Logging.LoggingDelegatingHandler>()
    .AddPolicyHandler(ShoppingWebExtensions.GetRetryPolicy())
    .AddPolicyHandler(ShoppingWebExtensions.GetCircuitBreackerPolicy());

builder.Services.AddHealthChecks()
    .AddUrlGroup(
        new Uri($"{builder.Configuration["ApiSettings:GatewayAddress"]}/health"), "ApiGateway", HealthStatus.Degraded
    );

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    //app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseExceptionHandler(exceptionHandlerApp =>
    {
        exceptionHandlerApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            // using static System.Net.Mime.MediaTypeNames;
            context.Response.ContentType = Text.Plain;

            await context.Response.WriteAsync("An exception was thrown.");

            var exceptionHandlerPathFeature =
                context.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionHandlerPathFeature?.Error is FileNotFoundException)
            {
                await context.Response.WriteAsync(" The file was not found.");
            }

            if (exceptionHandlerPathFeature?.Path == "/")
            {
                await context.Response.WriteAsync(" Page: Home.");
            }
        });
    });
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();
