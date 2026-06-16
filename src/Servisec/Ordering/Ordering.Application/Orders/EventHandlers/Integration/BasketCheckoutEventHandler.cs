using BuildingBlocks.Messaging.Events;
using MassTransit;
using Ordering.Application.Orders.Commands.CreateOrder;

namespace Ordering.Application.Orders.EventHandlers.Integration
{
    public class BasketCheckoutEventHandler
        (ISender sender, ILogger<BasketCheckoutEventHandler> logger)
        : IConsumer<BasketCheckoutEvent>
    {
        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            //Create new order and start order fulfillment process

            logger.LogInformation("Integration Event handled: {IntegrationEvent}", context.GetType().Name);

            var command = MapToCreateOrderCommand(context.Message);
            await sender.Send(command);

            //throw new NotImplementedException();
        }

        private CreateOrderCommand MapToCreateOrderCommand(BasketCheckoutEvent message)
        {
            // TODO: fix static order items!!!
            var addressDto = new AddressDto(
                message.FirstName, 
                message.LastName, 
                message.EmailAddress, 
                message.AddressLine,
                message.Country,
                message.State,
                message.ZipCode
                );
            var paymentDto = new PaymentDto(
                message.CardName,
                message.CardNumber,
                message.Expiration,
                message.CVV,
                message.PaymentMethod
                );
            var orderId = Guid.NewGuid();
            var orderDto = new OrderDto(
                Id: orderId,
                CustomerId: message.CustomerId,
                OrderName: message.UserName,
                ShippingAddress: addressDto,
                BillingAddress: addressDto,
                Payment: paymentDto,
                Status: Ordering.Domain.Enums.OrderStatus.Pending,
                OrderItems: [
                        new OrderItemDto(
                            orderId,
                            new Guid("f5159e70-17c3-4ff2-8991-dd3cfe7a89ad"),
                            2,
                            140000
                            ),
                        new OrderItemDto(
                            orderId,
                            new Guid("96fbe947-f65d-4126-b103-b45aa7947a62"),
                            1, 
                            80000
                            )
                    ]
                );
            return new CreateOrderCommand(orderDto);
        }
    }
}
