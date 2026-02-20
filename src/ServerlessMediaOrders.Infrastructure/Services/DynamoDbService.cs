using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Microsoft.Extensions.Options;
using ServerlessMediaOrders.Application.Interfaces;
using ServerlessMediaOrders.Domain.Entities;
using ServerlessMediaOrders.Domain.Enums;

namespace ServerlessMediaOrders.Infrastructure.Services;

public class DynamoDbService : IDynamoDbService
{
    private readonly IAmazonDynamoDB _dynamoDb;
    private readonly AwsOptions _options;

    public DynamoDbService(IAmazonDynamoDB dynamoDb, IOptions<AwsOptions> options)
    {
        _dynamoDb = dynamoDb;
        _options = options.Value;
    }

    public async Task AddStatusEventAsync(Guid orderId, OrderStatus status, string message, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        var request = new PutItemRequest
        {
            TableName = _options.DynamoDbTableName,
            Item = new Dictionary<string, AttributeValue>
            {
                ["OrderId"] = new AttributeValue { S = orderId.ToString() },
                ["Timestamp"] = new AttributeValue { S = now.ToString("O") },
                ["Status"] = new AttributeValue { S = status.ToString() },
                ["Message"] = new AttributeValue { S = message }
            }
        };

        await _dynamoDb.PutItemAsync(request, cancellationToken);
    }

    public async Task<IReadOnlyCollection<OrderStatusEvent>> GetStatusEventsAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var request = new QueryRequest
        {
            TableName = _options.DynamoDbTableName,
            KeyConditionExpression = "OrderId = :orderId",
            ExpressionAttributeValues = new Dictionary<string, AttributeValue>
            {
                [":orderId"] = new AttributeValue { S = orderId.ToString() }
            },
            ScanIndexForward = false
        };

        var response = await _dynamoDb.QueryAsync(request, cancellationToken);
        return response.Items.Select(x => new OrderStatusEvent
        {
            OrderId = x["OrderId"].S,
            Timestamp = DateTime.Parse(x["Timestamp"].S),
            Status = Enum.Parse<OrderStatus>(x["Status"].S),
            Message = x["Message"].S
        }).ToList();
    }
}
