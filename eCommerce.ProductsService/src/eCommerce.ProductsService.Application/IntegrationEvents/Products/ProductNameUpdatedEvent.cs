namespace eCommerce.ProductsService.Application.IntegrationEvents.Products;

public record ProductNameUpdatedEvent(
    Guid ProductID,
    string? NewName
);
