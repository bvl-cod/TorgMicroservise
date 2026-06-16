

namespace Catalog.API.Functions.Products.UpdateProduct
{
    public record UpdateProductCommand(Guid Id, string Name, List<string> Category, string Description, string ImageFile, decimal Price)
        : ICommand<UpdateProductResult>;
    public record UpdateProductResult (bool IsSuccess);
    internal class UpdateProductCommandHandler(
        IDocumentSession session
        //, ILogger<UpdateProductCommandHandler> logger
        ) 
        : ICommandHandler<UpdateProductCommand, UpdateProductResult>
    {
        public async Task<UpdateProductResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            //logger.LogInformation("UpdateProductCommandHandler.Handle called with {@Command}", command);
            // Business Logic to Update a product
            // Update product entity from command object
            // save 2 db
            // return UpdateProductResult result

            var product = await session.LoadAsync<Product>(command.Id, cancellationToken);
            if (product is null) 
            {
                throw new ProductNotFoundException(command.Id);
            };

            product.Name = command.Name;
            product.Category = command.Category;   
            product.Description = command.Description;
            product.ImageFile = command.ImageFile;
            product.Price = command.Price;

            // save 2 db
            session.Update(product);
            await session.SaveChangesAsync(cancellationToken);

            return new UpdateProductResult(true);
            //throw new NotImplementedException();
        }
    }
}
