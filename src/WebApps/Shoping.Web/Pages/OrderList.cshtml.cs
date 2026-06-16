using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Shopping.Web.Pages
{
    public class OrderListModel(
            IOrderingService orderingService,
            ILogger<OrderListModel> logger
        ): PageModel
    {
        public IEnumerable<OrderModel> Orders { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            // TODO: add session user
            var customerId = new Guid("ac6b8420-051c-49ce-9381-d29a234e71fb");
            //var customerId = new Guid("e0ffdfa6-c74c-4df1-b7ea-e9a63a74f3b5");
            var OrdersResponse = await orderingService.GetOrdersByCustomer(customerId);
            Orders= OrdersResponse.Orders;
            return Page();
        }
    }
}
