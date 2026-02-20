using Microsoft.Extensions.Logging;
using ServerlessMediaOrders.Application.DTOs;
using ServerlessMediaOrders.Application.Interfaces;
using ServerlessMediaOrders.Domain.Entities;
using ServerlessMediaOrders.Domain.Enums;

namespace ServerlessMediaOrders.Application.UseCases;

public class OrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IDynamoDbService _dynamoDbService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(IOrderRepository orderRepository, IDynamoDbService dynamoDbService, ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _dynamoDbService = dynamoDbService;
        _logger = logger;
    }

    public async Task<Order> CreateAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var order = new Order
        {
            UserId = request.UserId,
            FileKey = request.FileKey,
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        var createdOrder = await _orderRepository.AddAsync(order, cancellationToken);
        await _dynamoDbService.AddStatusEventAsync(createdOrder.Id, createdOrder.Status, "Order created.", cancellationToken);

        _logger.LogInformation("Order {OrderId} created for user {UserId}.", createdOrder.Id, createdOrder.UserId);
        return createdOrder;
    }

    public Task<Order?> GetByIdAsync(Guid orderId, CancellationToken cancellationToken = default) =>
        _orderRepository.GetByIdAsync(orderId, cancellationToken);

    public Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken = default) =>
        _orderRepository.GetAllAsync(cancellationToken);

    public async Task<bool> UpdateStatusAsync(Guid orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);
        if (order is null)
        {
            return false;
        }

        order.Status = request.Status;
        await _orderRepository.UpdateAsync(order, cancellationToken);

        var message = string.IsNullOrWhiteSpace(request.Message)
            ? $"Order moved to {request.Status}."
            : request.Message;

        await _dynamoDbService.AddStatusEventAsync(order.Id, order.Status, message, cancellationToken);

        _logger.LogInformation("Order {OrderId} status updated to {Status}.", order.Id, order.Status);
        return true;
    }
}
