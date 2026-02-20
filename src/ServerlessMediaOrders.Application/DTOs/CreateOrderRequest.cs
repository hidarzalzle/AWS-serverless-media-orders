namespace ServerlessMediaOrders.Application.DTOs;

public class CreateOrderRequest
{
    public string UserId { get; set; } = string.Empty;
    public string FileKey { get; set; } = string.Empty;
}
