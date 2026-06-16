

using Catalog.API.Functions.Products.UpdateProduct;

namespace Catalog.API.Functions.Products.DeleteProduct
{
    public record DeleteProductCommand(Guid Id)
        : ICommand<DeleteProductResult>;
    public record DeleteProductResult (bool IsSuccess);

    public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
    {
        public DeleteProductCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Product ID is required");
            
        }
    }

    internal class DeleteProductCommandHandler(
        IDocumentSession session
        //, ILogger<DeleteProductCommandHandler> logger
        ) 
        : ICommandHandler<DeleteProductCommand, DeleteProductResult>
    {
        public async Task<DeleteProductResult> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
        {
            //logger.LogInformation("DeleteProductCommandHandler.Handle called with {@Command}", command);
            // Business Logic to Delete a product
            // Delete product entity from command object
            // save 2 db
            // return DeleteProductResult result

            // save 2 db
            session.Delete<Product>(command.Id);
            await session.SaveChangesAsync(cancellationToken);

            return new DeleteProductResult(true);
            //throw new NotImplementedException();
        }
    }
}
