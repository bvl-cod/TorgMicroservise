
using System.Reflection.Metadata.Ecma335;

namespace Ordering.Infrastructure.Data.Extensions
{
    internal class InitialData
    {
        public static IEnumerable<Customer> Customers =>
            new List<Customer>
            {
                Customer.Create(CustomerId.Of(new Guid("ac6b8420-051c-49ce-9381-d29a234e71fb")),"mehmet", "mehmet@mail.ru"),
                Customer.Create(CustomerId.Of(new Guid("e0ffdfa6-c74c-4df1-b7ea-e9a63a74f3b5")),"john", "john@mail.ru")
            };

        public static IEnumerable<Product> Products =>
            new List<Product>
            {
                Product.Create(ProductId.Of(new Guid("f5159e70-17c3-4ff2-8991-dd3cfe7a89ad")), "модель шкаф зеркальный 80", 140000),
                Product.Create(ProductId.Of(new Guid("96fbe947-f65d-4126-b103-b45aa7947a62")), "модель Консоль", 80000),
                Product.Create(ProductId.Of(new Guid("7daeb0dd-d007-41e9-8352-6cd5d0b93d51")), "модель шкаф зеркальный 60", 20000),
                Product.Create(ProductId.Of(new Guid("7f571fa7-0899-44bf-9f55-b4ec20132760")), "модель Консоль низкая (бронза) комплект", 70000)

            };
        public static IEnumerable<Order> OrdersWithItems
        {
            get
            {
                var address1 = Address.Of("mehmet", "ozkaya", "mehmet@mail.ru", "Bahcelievler #4", "Turkey", "Istambul", "38050");
                var address2 = Address.Of("john", "doe", "john@mail.ru", "Brodwey #1", "England", "Nottingham", "08050");

                var payment1 = Payment.Of("mehmet", "5555566666444422", "12/28", "355", 1);
                var payment2 = Payment.Of("john", "8888866666444422", "12/28", "355", 1);

                var order1 = Order.Create(
                    OrderId.Of( Guid.NewGuid()),
                    CustomerId.Of(new Guid("ac6b8420-051c-49ce-9381-d29a234e71fb")),
                    OrderName.Of("Ord_1"),
                    shippingAddress: address1,
                    billingAddress: address1,
                    payment1
                    );
                order1.Add(ProductId.Of(new Guid("f5159e70-17c3-4ff2-8991-dd3cfe7a89ad")), 2, 140000);
                order1.Add(ProductId.Of(new Guid("96fbe947-f65d-4126-b103-b45aa7947a62")), 1, 80000);

                var order2 = Order.Create(
                    OrderId.Of( Guid.NewGuid()),
                    CustomerId.Of(new Guid("e0ffdfa6-c74c-4df1-b7ea-e9a63a74f3b5")),
                    OrderName.Of("Ord_2"),
                    shippingAddress: address2,
                    billingAddress: address2,
                    payment2
                    );
                order2.Add(ProductId.Of(new Guid("7daeb0dd-d007-41e9-8352-6cd5d0b93d51")), 1, 20000);
                order2.Add(ProductId.Of(new Guid("7f571fa7-0899-44bf-9f55-b4ec20132760")), 2, 70000);

                return new List<Order> { order1, order2 };
            }
        }
    }
}
