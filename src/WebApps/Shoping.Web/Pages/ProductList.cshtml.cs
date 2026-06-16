using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Shopping.Web.Pages
{
    public class ProductListModel(
        ICatalogService catalogService,
        IBasketService basketService,
        ILogger<ProductListModel> logger
        ) : PageModel
    {
        public long productCount { get; set; }
        public int pageCount { get; set; }
        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        private int PageSize = 3;


        public IEnumerable<string> CategoryList { get; set; } = [];
        public IEnumerable<ProductModel> ProductList { get; set; } = [];

        [BindProperty(SupportsGet = true)]
        public string SelectedCategory { get; set; } = default!;


        public async Task<IActionResult> OnGetAsync(string categoryName)
        {
            var response = await catalogService.GetProducts(CurrentPage, PageSize);
            productCount = response.ProductsCount;
            pageCount = (int)Math.Ceiling(decimal.Divide(response.ProductsCount, PageSize));

            CategoryList = response.Products.SelectMany(p => p.Category).Distinct();

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                ProductList = response.Products.Where(p=>p.Category.Contains(categoryName)).ToList();
                SelectedCategory=categoryName;
            }
            else { 
                ProductList = response.Products;
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
        {
            logger.LogInformation("Add to cart button clicked");
            var productResponse = await catalogService.GetProduct(productId);

            // TODO: add session user
            var basket = await basketService.LoadUserBasket("swn");
            basket.Items.Add(new ShoppingCarItemModel { 
                ProductId = productId,
                ProductName = productResponse.Product.Name,
                Price = productResponse.Product.Price,
                Quantity = 1,
                Color = "Black"
            });

            await basketService.StoreBasket(new StoreBasketRequest(basket));
            return RedirectToPage("Cart");
        }
    }
}
