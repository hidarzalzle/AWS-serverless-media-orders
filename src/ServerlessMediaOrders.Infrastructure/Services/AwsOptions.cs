namespace ServerlessMediaOrders.Infrastructure.Services;

public class AwsOptions
{
    public const string SectionName = "AWS";
    public string Region { get; set; } = "us-east-1";
    public string S3BucketName { get; set; } = string.Empty;
    public string DynamoDbTableName { get; set; } = "OrderStatusEvents";
}
