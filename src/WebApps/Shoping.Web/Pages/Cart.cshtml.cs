namespace Shopping.Web.Pages
{
    public class CartModel(
            IBasketService basketService,
            ILogger<CartModel> logger
        ) : PageModel
    {
        public ShoppingCartModel Cart { get; set; } = new ShoppingCartModel();
        public async Task<IActionResult> OnGetAsync()
        {
            // TODO: add session user
            Cart = await basketService.LoadUserBasket("swn");

            return Page();
        }

        public async Task<IActionResult> OnPostRemovetocartAsync(Guid productId)
        {
            logger.LogInformation("Remove to cart button clicked");
            // TODO: add session user
            Cart = await basketService.LoadUserBasket("swn");
            Cart.Items.RemoveAll(x => x.ProductId == productId);

            await basketService.StoreBasket(new StoreBasketRequest(Cart));
            return RedirectToPage();
        }
    }
}
