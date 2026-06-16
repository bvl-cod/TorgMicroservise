using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Services.AddSerilog(Common.Logging.SeriLogger.Configure(builder));


// Add services to the container
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddRateLimiter(rateLimiterOptions =>
{
    rateLimiterOptions.AddFixedWindowLimiter("fixed", options => {
        // maximum 5 request for 10 seconds
        options.Window = TimeSpan.FromSeconds(10);
        options.PermitLimit = 5;
    });
});

builder.Services.AddHealthChecks()
    .AddUrlGroup(
        new Uri($"{builder.Configuration["ReverseProxy:Clusters:catalog-cluster:Destinations:destination1:Address"]}/health"), "Catalog.Api",HealthStatus.Degraded
    )
    .AddUrlGroup(
        new Uri($"{builder.Configuration["ReverseProxy:Clusters:basket-cluster:Destinations:destination1:Address"]}/health"), "Basket.Api", HealthStatus.Degraded
    )
    .AddUrlGroup(
        new Uri($"{builder.Configuration["ReverseProxy:Clusters:ordering-cluster:Destinations:destination1:Address"]}/health"), "Ordering.Api", HealthStatus.Degraded
    );
var app = builder.Build();

// configure the http request pipeline
//app.MapGet("/", () => "Hello World!");

app.UseRateLimiter();

app.MapReverseProxy();

app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});

app.Run();
