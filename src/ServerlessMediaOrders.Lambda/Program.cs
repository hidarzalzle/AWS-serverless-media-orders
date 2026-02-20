using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.RuntimeSupport;
using Amazon.Lambda.Serialization.SystemTextJson;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ServerlessMediaOrders.Infrastructure.Extensions;
using ServerlessMediaOrders.Lambda;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((_, config) =>
    {
        config.AddJsonFile("appsettings.Development.json", optional: true);
        config.AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        services.AddInfrastructure(context.Configuration);
        services.AddScoped<OrderProcessingHandler>();
    })
    .Build();

await using var scope = host.Services.CreateAsyncScope();
var handler = scope.ServiceProvider.GetRequiredService<OrderProcessingHandler>();

var bootstrap = LambdaBootstrapBuilder
    .Create<APIGatewayProxyRequest>(handler.HandleAsync, new DefaultLambdaJsonSerializer())
    .Build();

await bootstrap.RunAsync();