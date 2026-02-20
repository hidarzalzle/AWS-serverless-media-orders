namespace ServerlessMediaOrders.Application.DTOs;

public class GeneratePresignedUrlResponse
{
    public string FileKey { get; set; } = string.Empty;
    public string UploadUrl { get; set; } = string.Empty;
}
