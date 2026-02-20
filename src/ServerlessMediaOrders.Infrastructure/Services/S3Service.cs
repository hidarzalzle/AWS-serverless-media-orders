using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using ServerlessMediaOrders.Application.Interfaces;

namespace ServerlessMediaOrders.Infrastructure.Services;

public class S3Service : IS3Service
{
    private readonly IAmazonS3 _s3;
    private readonly AwsOptions _awsOptions;

    public S3Service(IAmazonS3 s3, IOptions<AwsOptions> awsOptions)
    {
        _s3 = s3;
        _awsOptions = awsOptions.Value;
    }

    public Task<string> GeneratePresignedUploadUrlAsync(string objectKey, TimeSpan expiresIn, CancellationToken cancellationToken = default)
    {
        // AWS S3 pre-signed URL allows clients to upload files directly to S3 without proxying through the API server.
        var request = new GetPreSignedUrlRequest
        {
            BucketName = _awsOptions.S3BucketName,
            Key = objectKey,
            Verb = HttpVerb.PUT,
            Expires = DateTime.UtcNow.Add(expiresIn)
        };

        var url = _s3.GetPreSignedURL(request);
        return Task.FromResult(url);
    }
}
