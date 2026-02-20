using Amazon;
using Amazon.DynamoDBv2;
using Amazon.Runtime;
using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ServerlessMediaOrders.Application.Interfaces;
using ServerlessMediaOrders.Application.UseCases;
using ServerlessMediaOrders.Infrastructure.Data;
using ServerlessMediaOrders.Infrastructure.Repositories;
using ServerlessMediaOrders.Infrastructure.Services;

namespace ServerlessMediaOrders.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var awsOptions = new AwsOptions();
        configuration.GetSection(AwsOptions.SectionName).Bind(awsOptions);

        services.AddSingleton(awsOptions);

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("PostgreSql")));

        var credentials = new EnvironmentVariablesAWSCredentials();
        var region = RegionEndpoint.GetBySystemName(awsOptions.Region);

        services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(credentials, region));
        services.AddSingleton<IAmazonDynamoDB>(_ => new AmazonDynamoDBClient(credentials, region));

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IS3Service, S3Service>();
        services.AddScoped<IDynamoDbService, DynamoDbService>();

        services.AddScoped<OrderService>();
        services.AddScoped<FileService>();

        return services;
    }
}
