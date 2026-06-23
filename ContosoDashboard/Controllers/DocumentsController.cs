using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ContosoDashboard.Services;

namespace ContosoDashboard.Controllers;

[Authorize]
[Route("documents")]
public class DocumentsController : Controller
{
    private readonly IDocumentService _documentService;

    public DocumentsController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpGet("download/{documentId:int}")]
    public async Task<IActionResult> Download(int documentId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var result = await _documentService.OpenDocumentAsync(documentId, userId, preview: false, cancellationToken);
        if (result == null)
        {
            return NotFound();
        }

        return File(result.Stream, result.ContentType, result.FileName);
    }

    [HttpGet("preview/{documentId:int}")]
    public async Task<IActionResult> Preview(int documentId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        if (userId <= 0)
        {
            return Unauthorized();
        }

        var result = await _documentService.OpenDocumentAsync(documentId, userId, preview: true, cancellationToken);
        if (result == null)
        {
            return NotFound();
        }

        return File(result.Stream, result.ContentType);
    }

    private int GetCurrentUserId()
    {
        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claimValue, out var userId) ? userId : 0;
    }
}