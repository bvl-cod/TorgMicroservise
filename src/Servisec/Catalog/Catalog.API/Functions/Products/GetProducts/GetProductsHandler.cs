//using Marten.Linq.QueryHandlers;

namespace Catalog.API.Functions.Products.GetProducts
{
    public record GetProductsQuery(int? PageNumber = 1, int? PageSize = 10) : IQuery<GetProductsResult>;
    public record GetProductsResult(IEnumerable<Product> Products, long ProductsCount);
    internal class GetProductsQueryHandler 
        (IDocumentSession session
        //, ILogger<GetProductsQueryHandler> logger
        )
        : IQueryHandler<GetProductsQuery, GetProductsResult>
    {
        public async Task<GetProductsResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
        {
            //logger.LogInformation("GetProductsQueryHandler.Handle called with {@Query}", query);
            var products = await session.Query<Product>().ToPagedListAsync(query.PageNumber ?? 1, query.PageSize ?? 10, cancellationToken);
            var productCount=await session.Query<Product>().LongCountAsync(cancellationToken);
            return new GetProductsResult(products, productCount);
        }
    }
}
