
using Discount.Grpc;

namespace Basket.API.Basket.StoreBasket
{
    public record StoreBasketComand(ShoppingCart Cart): ICommand<StoreBasketResult>;
    public record StoreBasketResult(string UserName);

    public class StoreBasketCommandValidator: AbstractValidator<StoreBasketComand>
    {
        public StoreBasketCommandValidator()
        {
            RuleFor(x => x.Cart).NotNull().WithMessage("Cart can not be null");
            RuleFor(x => x.Cart.UserName).NotEmpty().WithMessage("User Name is required");
        }
    }
    public class StoreBasketCommandHandler(IBasketRepository repository, DiscountProtoService.DiscountProtoServiceClient discountProto)
        : ICommandHandler<StoreBasketComand, StoreBasketResult>
    {
        public async Task<StoreBasketResult> Handle(StoreBasketComand command, CancellationToken cancellationToken)
        {
            //  communicate with Discount.GRPC and calculate latest price of product into sc
            await DeductDiscount(command.Cart, cancellationToken);
            await repository.StoreBasket(command.Cart, cancellationToken);
            //  store basket in db (use Marten upsert - if exsist = update, if not exsist = insert
            //  Update cache

            return new StoreBasketResult(command.Cart.UserName);
        }

        private async Task DeductDiscount(ShoppingCart cart, CancellationToken cancellationToken)
        {
            foreach (var item in cart.Items)
            {
                var coupon = await discountProto.GetDiscountAsync(new GetDiscountRequest { ProductName = item.ProductName }, cancellationToken:cancellationToken);
                item.Price -= coupon.Amount;
            }

        }
    }
}
