using eCommerce.ProductsService.Application.Abstractions.Messaging;
using eCommerce.ProductsService.Application.Commons.Bases;
using eCommerce.ProductsService.Application.IntegrationEvents.Products;
using eCommerce.ProductsService.Application.Interfaces.Messaging;
using eCommerce.ProductsService.Application.Interfaces.Services;
using eCommerce.ProductsService.Domain.Entities;
using Mapster;

namespace eCommerce.ProductsService.Application.UseCases.Products.Commands.UpdateProduct;

internal sealed class UpdateProductHandler(
    IUnitOfWork unitOfWork,
    HandlerExecutor handlerExecutor,
    IRabbitMQPublisher rabbitMQPublisher)
    : ICommandHandler<UpdateProductCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly HandlerExecutor _handlerExecutor = handlerExecutor;
    private readonly IRabbitMQPublisher _rabbitMQPublisher = rabbitMQPublisher;

    public async Task<BaseResponse<bool>> Handle(UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        return await _handlerExecutor.ExecuteAsync(
            command,
            () => UpdateProductAsync(command, cancellationToken),
            cancellationToken
            );
    }

    private async Task<BaseResponse<bool>> UpdateProductAsync(UpdateProductCommand command,
        CancellationToken cancellationToken)
    {
        var response = new BaseResponse<bool>();

        try
        {
            var product = await _unitOfWork.ProductRepository
                .GetProductByIdAsync(command.ProductID, cancellationToken);

            if (product is null)
            {
                response.IsSuccess = false;
                response.Message = "Product not found.";
                return response;
            }

            bool isProductNameChanged = command.Name != product.Name;

            command.Adapt<Product>();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (isProductNameChanged)
            {
                string routingKey = "product.update.name";
                var message = new ProductNameUpdatedEvent(product.ProductID, command.Name);
                await _rabbitMQPublisher.PublishAsync(routingKey, message, cancellationToken);
            }
            //_unitOfWork.ProductRepository.UpdateProduct(product);
            response.IsSuccess = true;
            response.Message = "Product updated successfully.";
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.Message = $"An error occurred while updating the product {ex.Message}";
        }

        return response;
    }
}
