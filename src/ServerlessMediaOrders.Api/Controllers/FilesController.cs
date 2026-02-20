using Microsoft.AspNetCore.Mvc;
using ServerlessMediaOrders.Application.DTOs;
using ServerlessMediaOrders.Application.UseCases;

namespace ServerlessMediaOrders.Api.Controllers;

[ApiController]
[Route("files")]
public class FilesController : ControllerBase
{
    private readonly FileService _fileService;

    public FilesController(FileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("presigned-url")]
    public async Task<IActionResult> CreatePresignedUploadUrl([FromBody] GeneratePresignedUrlRequest request, CancellationToken cancellationToken)
    {
        var response = await _fileService.CreatePresignedUploadUrlAsync(request, cancellationToken);
        return Ok(response);
    }
}
