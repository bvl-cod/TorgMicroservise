using Discount.Grpc.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data
{
    public class DiscountContext: DbContext
    {
        public DbSet<Coupon> Coupons { get; set; } = default!;

        public DiscountContext(DbContextOptions<DiscountContext> options) : base(options) { 
        
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon { Id=1, ProductName="модель шкаф зеркальный 60", Description= "Caprigo шкаф зеркальный Discount", Amount = 10000 },
                new Coupon { Id=2, ProductName= "модель Консоль", Description= "Caprigo модель Консоль Discount", Amount = 12000 }
                );
        }
    }

}
