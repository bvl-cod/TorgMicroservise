using Discount.Grpc.Data;
using Discount.Grpc.Services;
using HealthChecks.UI.Client;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Logging.ClearProviders();
builder.Services.AddSerilog(Common.Logging.SeriLogger.Configure(builder));

builder.Services.AddGrpc();

builder.Services.AddDbContext<DiscountContext>(opts =>
{
    opts.UseSqlite(builder.Configuration.GetConnectionString("Database"));
});

//builder.Services.AddHealthChecks()
//    .AddSqlite(builder.Configuration.GetConnectionString("Database")!);
builder.Services.AddGrpcHealthChecks()
                .AddCheck("DiscountGrpc", () => HealthCheckResult.Healthy());

var app = builder.Build();

// Configure the HTTP request pipeline.
//app.MapGrpcService<GreeterService>();
app.UseMigration();
app.MapGrpcService<DiscountService>();

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.MapGrpcHealthChecksService();
//app.UseHealthChecks("/health",
//    new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
//    {
//        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
//    });

app.Run();
