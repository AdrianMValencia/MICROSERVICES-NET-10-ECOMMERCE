namespace eCommerce.ProductsService.Application.Interfaces.Messaging;

public interface IRabbitMQPublisher
{
    Task PublishAsync<T>(string routingKey, T message, CancellationToken cancellationToken);
}
