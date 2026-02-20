using ServerlessMediaOrders.Domain.Entities;
using ServerlessMediaOrders.Domain.Enums;

namespace ServerlessMediaOrders.Application.Interfaces;

public interface IDynamoDbService
{
    Task AddStatusEventAsync(Guid orderId, OrderStatus status, string message, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<OrderStatusEvent>> GetStatusEventsAsync(Guid orderId, CancellationToken cancellationToken = default);
}
