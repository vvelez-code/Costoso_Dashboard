using ContosoDashboard.Models;

namespace ContosoDashboard.Services;

public interface IDocumentService
{
    Task<IReadOnlyList<Document>> GetOwnedDocumentsAsync(int userId);
    Task<IReadOnlyList<Document>> GetRecentDocumentsAsync(int userId, int count = 5);
    Task<int> GetAccessibleDocumentCountAsync(int userId);
    Task<Document?> GetDocumentByIdAsync(int documentId, int userId);
    Task<DocumentOperationResult> UploadDocumentAsync(DocumentUploadRequest request, CancellationToken cancellationToken = default);
    Task<DocumentOperationResult> UpdateDocumentAsync(DocumentUpdateRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteDocumentAsync(int documentId, int userId, CancellationToken cancellationToken = default);
    Task<DocumentStreamResult?> OpenDocumentAsync(int documentId, int userId, bool preview, CancellationToken cancellationToken = default);
}

public sealed class DocumentUploadRequest
{
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public int? ProjectId { get; set; }
    public string? Tags { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public Stream FileStream { get; set; } = Stream.Null;
}

public sealed class DocumentUpdateRequest
{
    public int DocumentId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Tags { get; set; }
}

public sealed class DocumentOperationResult
{
    public bool Succeeded { get; init; }
    public string Message { get; init; } = string.Empty;
    public Document? Document { get; init; }

    public static DocumentOperationResult Success(Document document, string message)
    {
        return new DocumentOperationResult { Succeeded = true, Message = message, Document = document };
    }

    public static DocumentOperationResult Failure(string message)
    {
        return new DocumentOperationResult { Succeeded = false, Message = message };
    }
}

public sealed class DocumentStreamResult
{
    public Stream Stream { get; init; } = Stream.Null;
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = "application/octet-stream";
    public bool Inline { get; init; }
}