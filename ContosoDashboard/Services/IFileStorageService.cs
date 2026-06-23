namespace ContosoDashboard.Services;

public interface IFileStorageService
{
    Task SaveAsync(Stream fileStream, string relativePath, CancellationToken cancellationToken = default);
    Task<Stream> OpenReadAsync(string relativePath, CancellationToken cancellationToken = default);
    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
    bool Exists(string relativePath);
}