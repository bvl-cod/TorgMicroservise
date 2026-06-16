using Microsoft.EntityFrameworkCore;
using Polly;
using Serilog;

namespace Discount.Grpc.Data
{
    public static class Extentions
    {
        public static IApplicationBuilder UseMigration(this IApplicationBuilder app) { 

            using var scope = app.ApplicationServices.CreateScope();
            using var dbContext = scope.ServiceProvider.GetRequiredService<DiscountContext>();
            //var logger = scope.ServiceProvider.GetRequiredService<ILogger<DiscountContext>>();

            var retry = Policy.Handle<Exception>()
                .Or<System.AggregateException>()
            .WaitAndRetry(
                retryCount: 5,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (exception, retryCount, context) =>
                {
                    Log.Error($"Retry {retryCount} of {context.PolicyKey} at {context.OperationKey}, due to:{exception}.");
                });
            retry.Execute(() => Task.Run(() => dbContext.Database.MigrateAsync()).Wait());
            
            //dbContext.Database.MigrateAsync();
            return app;
        }
    }
}
