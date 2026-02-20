using ServerlessMediaOrders.Domain.Enums;

namespace ServerlessMediaOrders.Domain.Entities;

public class OrderStatusEvent
{
    public string OrderId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
