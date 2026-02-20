using ServerlessMediaOrders.Domain.Enums;

namespace ServerlessMediaOrders.Application.DTOs;

public class UpdateOrderStatusRequest
{
    public OrderStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;
}
