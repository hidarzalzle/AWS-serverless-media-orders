using ServerlessMediaOrders.Application.DTOs;
using ServerlessMediaOrders.Application.Interfaces;

namespace ServerlessMediaOrders.Application.UseCases;

public class FileService
{
    private readonly IS3Service _s3Service;

    public FileService(IS3Service s3Service)
    {
        _s3Service = s3Service;
    }

    public async Task<GeneratePresignedUrlResponse> CreatePresignedUploadUrlAsync(GeneratePresignedUrlRequest request, CancellationToken cancellationToken = default)
    {
        var sanitizedFileName = string.IsNullOrWhiteSpace(request.FileName) ? "upload.bin" : request.FileName.Trim();
        var fileKey = $"orders/{DateTime.UtcNow:yyyy/MM/dd}/{Guid.NewGuid()}-{sanitizedFileName}";

        var url = await _s3Service.GeneratePresignedUploadUrlAsync(fileKey, TimeSpan.FromMinutes(15), cancellationToken);
        return new GeneratePresignedUrlResponse
        {
            FileKey = fileKey,
            UploadUrl = url
        };
    }
}
