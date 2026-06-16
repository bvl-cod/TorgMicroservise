namespace Shopping.Web.Pages
{
    public class CheckoutModel(
        IBasketService basketService,
        ILogger<CheckoutModel> logger
        ) : PageModel
    {
        [BindProperty]
        public BasketCheckoutModel Order { get; set; } = default!;

        public ShoppingCartModel Cart { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            // TODO: add session user
            Cart = await basketService.LoadUserBasket("swn");

            return Page();
        }
        
        public async Task<IActionResult> OnPostCheckOutAsync()
        {
            logger.LogInformation("Checkout button clicked");
            // TODO: add session user
            Cart = await basketService.LoadUserBasket("swn");
            if (!ModelState.IsValid) { 
                return Page();
            }
            // TODO: add session user
            Order.CustomerId = new Guid("ac6b8420-051c-49ce-9381-d29a234e71fb");
            Order.UserName=Cart.UserName;
            Order.TotalPrice = Cart.TotalPrice;

            await basketService.CheckoutBasket(new CheckoutBasketRequest(Order));
            return RedirectToPage("Confirmation", "OrderSubmitted");
        }
    }
}
