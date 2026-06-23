using Microsoft.EntityFrameworkCore;
using ContosoDashboard.Data;
using ContosoDashboard.Models;

namespace ContosoDashboard.Services;

public class DocumentService : IDocumentService
{
    private const long MaxFileSizeBytes = 25 * 1024 * 1024;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".jpg", ".jpeg", ".png"
    };

    private static readonly HashSet<string> PreviewableExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".jpg", ".jpeg", ".png"
    };

    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _fileStorageService;

    public DocumentService(ApplicationDbContext context, IFileStorageService fileStorageService)
    {
        _context = context;
        _fileStorageService = fileStorageService;
    }

    public async Task<IReadOnlyList<Document>> GetOwnedDocumentsAsync(int userId)
    {
        return await _context.Documents
            .Include(d => d.Project)
            .Where(d => d.UploadedByUserId == userId)
            .OrderByDescending(d => d.UploadDateUtc)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Document>> GetRecentDocumentsAsync(int userId, int count = 5)
    {
        return await _context.Documents
            .Where(d => d.UploadedByUserId == userId)
            .OrderByDescending(d => d.UploadDateUtc)
            .Take(count)
            .ToListAsync();
    }

    public Task<int> GetAccessibleDocumentCountAsync(int userId)
    {
        return _context.Documents.CountAsync(d => d.UploadedByUserId == userId);
    }

    public async Task<Document?> GetDocumentByIdAsync(int documentId, int userId)
    {
        return await GetAuthorizedDocumentQuery(userId)
            .Include(d => d.Project)
            .FirstOrDefaultAsync(d => d.DocumentId == documentId);
    }

    public async Task<DocumentOperationResult> UploadDocumentAsync(DocumentUploadRequest request, CancellationToken cancellationToken = default)
    {
        var validationError = await ValidateUploadAsync(request);
        if (!string.IsNullOrEmpty(validationError))
        {
            return DocumentOperationResult.Failure(validationError);
        }

        var extension = Path.GetExtension(request.FileName);
        var relativePath = BuildRelativePath(request.UserId, request.ProjectId, extension);
        var storedFileName = Path.GetFileName(relativePath);

        try
        {
            await _fileStorageService.SaveAsync(request.FileStream, relativePath, cancellationToken);

            var document = new Document
            {
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                Category = request.Category.Trim(),
                OriginalFileName = request.FileName,
                StoredFileName = storedFileName,
                FilePath = relativePath,
                FileSizeBytes = request.FileSizeBytes,
                FileType = NormalizeContentType(request.ContentType, extension),
                Tags = request.Tags?.Trim(),
                UploadDateUtc = DateTime.UtcNow,
                UploadedByUserId = request.UserId,
                ProjectId = request.ProjectId
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync(cancellationToken);

            await LogActivityAsync(document.DocumentId, request.UserId, DocumentActivityType.Upload, "Documento subido", cancellationToken);

            return DocumentOperationResult.Success(document, "Documento subido correctamente.");
        }
        catch
        {
            if (_fileStorageService.Exists(relativePath))
            {
                await _fileStorageService.DeleteAsync(relativePath, cancellationToken);
            }

            return DocumentOperationResult.Failure("La carga fallo y no se guardo ningun documento.");
        }
    }

    public async Task<DocumentOperationResult> UpdateDocumentAsync(DocumentUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var document = await _context.Documents.FirstOrDefaultAsync(d => d.DocumentId == request.DocumentId, cancellationToken);
        if (document == null)
        {
            return DocumentOperationResult.Failure("Documento no encontrado.");
        }

        if (!await CanManageDocumentAsync(document, request.UserId))
        {
            return DocumentOperationResult.Failure("No tienes permiso para actualizar este documento.");
        }

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Category))
        {
            return DocumentOperationResult.Failure("El titulo y la categoria son obligatorios.");
        }

        document.Title = request.Title.Trim();
        document.Description = request.Description?.Trim();
        document.Category = request.Category.Trim();
        document.Tags = request.Tags?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
        await LogActivityAsync(document.DocumentId, request.UserId, DocumentActivityType.MetadataUpdate, "Metadatos del documento actualizados", cancellationToken);

        return DocumentOperationResult.Success(document, "Documento actualizado correctamente.");
    }

    public async Task<bool> DeleteDocumentAsync(int documentId, int userId, CancellationToken cancellationToken = default)
    {
        var document = await _context.Documents.FirstOrDefaultAsync(d => d.DocumentId == documentId, cancellationToken);
        if (document == null || !await CanManageDocumentAsync(document, userId))
        {
            return false;
        }

        await LogActivityAsync(document.DocumentId, userId, DocumentActivityType.Delete, "Documento eliminado", cancellationToken);
        await _fileStorageService.DeleteAsync(document.FilePath, cancellationToken);
        _context.Documents.Remove(document);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<DocumentStreamResult?> OpenDocumentAsync(int documentId, int userId, bool preview, CancellationToken cancellationToken = default)
    {
        var document = await GetDocumentByIdAsync(documentId, userId);
        if (document == null || !_fileStorageService.Exists(document.FilePath))
        {
            return null;
        }

        var extension = Path.GetExtension(document.OriginalFileName);
        if (preview && !PreviewableExtensions.Contains(extension))
        {
            return null;
        }

        var activityType = preview ? DocumentActivityType.Preview : DocumentActivityType.Download;
        await LogActivityAsync(document.DocumentId, userId, activityType, preview ? "Vista previa del documento" : "Documento descargado", cancellationToken);

        return new DocumentStreamResult
        {
            Stream = await _fileStorageService.OpenReadAsync(document.FilePath, cancellationToken),
            FileName = document.OriginalFileName,
            ContentType = document.FileType,
            Inline = preview
        };
    }

    private async Task<string?> ValidateUploadAsync(DocumentUploadRequest request)
    {
        if (request.UserId <= 0)
        {
            return "Debes iniciar sesion para subir documentos.";
        }

        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Category))
        {
            return "El titulo y la categoria son obligatorios.";
        }

        if (request.FileStream == Stream.Null || string.IsNullOrWhiteSpace(request.FileName))
        {
            return "Selecciona un archivo para subirlo.";
        }

        if (request.FileSizeBytes <= 0)
        {
            return "El archivo seleccionado esta vacio.";
        }

        if (request.FileSizeBytes > MaxFileSizeBytes)
        {
            return "No se admiten archivos de mas de 25 MB.";
        }

        var extension = Path.GetExtension(request.FileName);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
        {
            return "Este tipo de archivo no es compatible.";
        }

        if (request.ProjectId.HasValue && !await CanUploadToProjectAsync(request.ProjectId.Value, request.UserId))
        {
            return "No tienes permiso para subir documentos al proyecto seleccionado.";
        }

        return null;
    }

    private async Task<bool> CanUploadToProjectAsync(int projectId, int userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user?.Role == UserRole.Administrator)
        {
            return true;
        }

        return await _context.Projects.AnyAsync(p => p.ProjectId == projectId &&
            (p.ProjectManagerId == userId || p.ProjectMembers.Any(pm => pm.UserId == userId)));
    }

    private async Task<bool> CanManageDocumentAsync(Document document, int userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
        if (user == null)
        {
            return false;
        }

        if (user.Role == UserRole.Administrator || document.UploadedByUserId == userId)
        {
            return true;
        }

        if (document.ProjectId.HasValue)
        {
            return await _context.Projects.AnyAsync(p => p.ProjectId == document.ProjectId.Value && p.ProjectManagerId == userId);
        }

        return false;
    }

    private IQueryable<Document> GetAuthorizedDocumentQuery(int userId)
    {
        return _context.Documents.Where(d => d.UploadedByUserId == userId
            || (d.ProjectId.HasValue && d.Project!.ProjectManagerId == userId)
            || (d.ProjectId.HasValue && d.Project!.ProjectMembers.Any(pm => pm.UserId == userId))
            || d.Shares.Any(s => s.SharedWithUserId == userId)
            || _context.Users.Any(u => u.UserId == userId && u.Role == UserRole.Administrator));
    }

    private async Task LogActivityAsync(int documentId, int userId, DocumentActivityType activityType, string details, CancellationToken cancellationToken)
    {
        _context.DocumentActivities.Add(new DocumentActivity
        {
            DocumentId = documentId,
            UserId = userId,
            ActivityType = activityType,
            Details = details,
            OccurredAtUtc = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string BuildRelativePath(int userId, int? projectId, string extension)
    {
        var ownerSegment = userId.ToString();
        var projectSegment = projectId?.ToString() ?? "personal";
        return Path.Combine(ownerSegment, projectSegment, $"{Guid.NewGuid():N}{extension}")
            .Replace('\\', '/');
    }

    private static string NormalizeContentType(string contentType, string extension)
    {
        if (!string.IsNullOrWhiteSpace(contentType))
        {
            return contentType;
        }

        return extension.ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".txt" => "text/plain",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };
    }
}