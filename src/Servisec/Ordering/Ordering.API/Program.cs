using MassTransit;
using Microsoft.Data.SqlClient;
using Ordering.API;
using Ordering.Application;
using Ordering.Infrastructure;
using Ordering.Infrastructure.Data.Extensions;
using Polly;
using Serilog;
using static Azure.Core.HttpHeader;

var builder = WebApplication.CreateBuilder(args);

//------------------------------------
// Add services to the container
// Infrastructure - EF Core
// Application - Mediatr
// API - Carter, HealthChecks, ...
builder.Logging.ClearProviders();
builder.Services.AddSerilog(Common.Logging.SeriLogger.Configure(builder));

builder.Services
    .AddApplicationServices(builder.Configuration)
    .AddInfrastructureServices(builder.Configuration)
    .AddWebServices(builder.Configuration);
//------------------------------------

var app = builder.Build();

// Configure the HTTP request pipeline
// app.MapGet("/", () => "Hello World!");
app.UseApiServices();

if (app.Environment.IsDevelopment())
{
    var retry = Policy.Handle<Microsoft.Data.SqlClient.SqlException>()
        .Or<System.AggregateException>()
        //.Handle<Exception>()
    .WaitAndRetry(
        retryCount: 5,
        sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
        onRetry: (exception, retryCount, context) =>
        {
            Log.Error($"Retry {retryCount} of {context.PolicyKey} at {context.OperationKey}, due to:{exception}.");
        });
    retry.Execute(() => Task.Run(app.InitializeDatabaseAsync).Wait());
}


app.Run();
