using Shopping.Web.Models.Basket;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;   

namespace Shopping.Web.Pages
{
    public class IndexModel(
        ICatalogService catalogService, 
        IBasketService basketService, 
        ILogger<IndexModel> logger
        ) : PageModel
    {
        //private readonly ILogger<IndexModel> _logger;

        public IEnumerable<ProductModel> ProductList { get; set; } = new List<ProductModel>();
        public long productCount { get; set; }
        public int pageCount { get; set; }
        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;
        private int PageSize = 3;

        public async Task<IActionResult> OnGetAsync()
        {
            logger.LogDebug("Index page visited");

            var result = await catalogService.GetProducts(CurrentPage, PageSize);
            ProductList=result.Products;
            productCount=result.ProductsCount;
            pageCount = (int)Math.Ceiling(decimal.Divide(result.ProductsCount, PageSize));// (result.ProductsCount/3);
            return Page();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
        {
            logger.LogDebug("Add to cart button clicked");
            var productResponse = await catalogService.GetProduct(productId);
            
            // TODO: add session user
            var basket = await basketService.LoadUserBasket("swn");//basketService
            basket.Items.Add(new ShoppingCarItemModel
            {
                ProductId = productId,
                ProductName = productResponse.Product.Name,
                Price = productResponse.Product.Price,
                Quantity = 1,
                Color = "Black"
            });
            await basketService.StoreBasket(new StoreBasketRequest(basket));
            return RedirectToPage("Cart");
        }

        //private static async Task<ShoppingCartModel> LoadUserBasket(IBasketService basketService1)
        //{
        //    var userName = "swn";
        //    ShoppingCartModel basket;
        //    try
        //    {
        //        var getBasketResponse = await basketService1.GetBasket(userName);
        //        basket = getBasketResponse.Cart;
        //    }
        //    catch(Exception ex)
        //    {
        //        basket = new ShoppingCartModel
        //        {
        //            UserName = userName,
        //            Items = []
        //        };

        //    }
        //    return basket;
        //}

        //private readonly IProductRepository _productRepository;
        //private readonly ICartRepository _cartRepository;

        //public IndexModel(ILogger<IndexModel> logger)
        //{
        //    _logger = logger;
        //}


        //public async Task<IActionResult> OnGetAsync()
        //{
        //    ProductList = await _productRepository.GetProducts();
        //    return Page();
        //}

        //public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        //{
        //    //if (!User.Identity.IsAuthenticated)
        //    //    return RedirectToPage("./Account/Login", new { area = "Identity" });

        //    await _cartRepository.AddItem("test", productId);
        //    return RedirectToPage("Cart");
        //}
    }
}
