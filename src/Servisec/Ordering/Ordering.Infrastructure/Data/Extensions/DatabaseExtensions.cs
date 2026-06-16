
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Ordering.Infrastructure.Data.Extensions
{
    public static class DatabaseExtensions
    {

        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var logger = app.Services.GetRequiredService<ILogger<DbContext>>();
            context.Database.MigrateAsync().GetAwaiter().GetResult();


            await SeedAsync(context, logger);
        }
        //private static int retryForAvailability = 0;

        private static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
        {
            try
            {
                logger.LogInformation("Migrating db for Customer");
                await SeedCustomerAsync(context, logger);
                logger.LogInformation("Migrating db for Product");
                await SeedProductAsync(context, logger);
                logger.LogInformation("Migrating db for Orders");
                await SeedOrdersWithItemsAsync(context, logger);
            }
            catch(Exception ex)
            {
                logger.LogError(ex, "An error occurred while migrating the db used on context");
                //if (retryForAvailability < 50)
                //{
                //    retryForAvailability++;
                //    System.Threading.Thread.Sleep(2000);
                //    await SeedAsync(context, logger);
                //}
            }
        }

        private static async Task SeedCustomerAsync(ApplicationDbContext context, ILogger logger)
        {
            if (!await context.Customers.AnyAsync())
            {
                await context.Customers.AddRangeAsync(InitialData.Customers);
                await context.SaveChangesAsync();
                logger.LogInformation("Migrating db for Customers complete");
            }
            else logger.LogInformation("Migrating db for Customers Not needed");
        }

        private static async Task SeedProductAsync(ApplicationDbContext context, ILogger logger)
        {
            if (!await context.Products.AnyAsync())
            {
                await context.Products.AddRangeAsync(InitialData.Products);
                await context.SaveChangesAsync();
                logger.LogInformation("Migrating db for Products complete");
            }
            else logger.LogInformation("Migrating db for Products Not needed");
        }

        private static async Task SeedOrdersWithItemsAsync(ApplicationDbContext context, ILogger logger)
        {
            if (!await context.Orders.AnyAsync())
            {
                await context.Orders.AddRangeAsync(InitialData.OrdersWithItems);
                await context.SaveChangesAsync();
                logger.LogInformation("Migrating db for Orders complete");
            }
            else logger.LogInformation("Migrating db for Orders Not needed");
        }

    }
}
