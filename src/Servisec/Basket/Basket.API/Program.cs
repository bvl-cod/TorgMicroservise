using BuildingBlocks.Exceptions.Handler;
using BuildingBlocks.Messaging.MassTransit;
using Discount.Grpc;
using Elasticsearch.Net;
using HealthChecks.UI.Client;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;
using Weasel.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container

#region App services
builder.Logging.ClearProviders();
builder.Services.AddSerilog(Common.Logging.SeriLogger.Configure(builder));

var assembly = typeof(Program).Assembly;
builder.Services.AddCarter();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(assembly);
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
    config.AddOpenBehavior(typeof(ValidationBehaviors<,>));
});

// for work ...CommandValidator
builder.Services.AddValidatorsFromAssembly(assembly);
#endregion

#region Data Services
builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("Database")!);
    opts.Schema.For<ShoppingCart>().Identity(x=>x.UserName);

    if (builder.Environment.IsDevelopment()) opts.AutoCreateSchemaObjects = AutoCreate.All;//CreateOrUpdate;

}).UseLightweightSessions();

builder.Services.AddScoped<IBasketRepository, BasketRepository>();


// scrutor registration
builder.Services.Decorate<IBasketRepository, CachedBasketRepository>();

//// manual registration!
//builder.Services.AddScoped<IBasketRepository>(provider =>
//{
//    var basketRepository = provider.GetRequiredService<BasketRepository>();
//    return new CachedBasketRepository(basketRepository,provider.GetRequiredService<IDistributedCache>());
//});// CachedBasketRepository>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.GetConnectionString("Redis");
    //options.InstanceName = "Basket";
});
#endregion

#region Grpc Services
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["GrpcSettings:DiscountUrl"]!);
})// Ignore certificate
    .ConfigurePrimaryHttpMessageHandler(() =>
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        return handler;
    });
#endregion

#region Async Communication Services

builder.Services.AddMessageBroker(builder.Configuration);

#endregion

#region cross-cutting services
builder.Services.AddExceptionHandler<CustomerExceptionHandler>();

builder.Services.AddHealthChecks()
    .AddNpgSql(builder.Configuration.GetConnectionString("Database")!)
    .AddRedis(builder.Configuration.GetConnectionString("Redis")!);
//builder.Services.AddGrpcHealthChecks()
//    .AddCheck("Sample", () => HealthCheckResult.Healthy());

#endregion

var app = builder.Build();

// Configure the HTTP request pipeline
app.MapCarter();

app.UseExceptionHandler(options => { });

app.UseHealthChecks("/health",
    new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
    {
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

app.Run();
