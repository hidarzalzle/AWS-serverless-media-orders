using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Microsoft.Extensions.Logging;
using ServerlessMediaOrders.Application.DTOs;
using ServerlessMediaOrders.Application.UseCases;
using ServerlessMediaOrders.Domain.Enums;
using System.Text.Json;

namespace ServerlessMediaOrders.Lambda;

public class OrderProcessingHandler
{
    private readonly OrderService _orderService;
    private readonly ILogger<OrderProcessingHandler> _logger;

    public OrderProcessingHandler(OrderService orderService, ILogger<OrderProcessingHandler> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    public async Task<APIGatewayProxyResponse> HandleAsync(APIGatewayProxyRequest request, ILambdaContext context)
    {
        var payload = JsonSerializer.Deserialize<ProcessOrderRequest>(request.Body ?? "{}", new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (payload?.OrderId is null || !Guid.TryParse(payload.OrderId, out var orderId))
        {
            return new APIGatewayProxyResponse { StatusCode = 400, Body = "Invalid OrderId" };
        }

        _logger.LogInformation("Lambda processing started for order {OrderId}", orderId);

        var processingUpdate = await _orderService.UpdateStatusAsync(orderId, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Processing,
            Message = "Lambda started processing uploaded media file."
        });

        if (!processingUpdate)
        {
            return new APIGatewayProxyResponse { StatusCode = 404, Body = "Order not found" };
        }

        await Task.Delay(TimeSpan.FromSeconds(2));

        await _orderService.UpdateStatusAsync(orderId, new UpdateOrderStatusRequest
        {
            Status = OrderStatus.Completed,
            Message = "Lambda processing complete."
        });

        return new APIGatewayProxyResponse
        {
            StatusCode = 200,
            Body = JsonSerializer.Serialize(new { message = "Order processed", orderId })
        };
    }

    private class ProcessOrderRequest
    {
        public string? OrderId { get; set; }
    }
}
