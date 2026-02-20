namespace ServerlessMediaOrders.Application.Interfaces;

public interface IS3Service
{
    Task<string> GeneratePresignedUploadUrlAsync(string objectKey, TimeSpan expiresIn, CancellationToken cancellationToken = default);
}
