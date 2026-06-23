namespace ContosoDashboard.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _storageRoot;

    public LocalFileStorageService(IConfiguration configuration, IWebHostEnvironment environment)
    {
        var configuredRoot = configuration["DocumentStorage:RootPath"];
        configuredRoot = string.IsNullOrWhiteSpace(configuredRoot)
            ? Path.Combine("AppData", "uploads")
            : configuredRoot;

        _storageRoot = Path.IsPathRooted(configuredRoot)
            ? configuredRoot
            : Path.Combine(environment.ContentRootPath, configuredRoot);

        _storageRoot = Path.GetFullPath(_storageRoot)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        Directory.CreateDirectory(_storageRoot);
    }

    public async Task SaveAsync(Stream fileStream, string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(relativePath);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        fileStream.Position = 0;
        await using var destination = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await fileStream.CopyToAsync(destination, cancellationToken);
    }

    public Task<Stream> OpenReadAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(relativePath);
        Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var fullPath = GetFullPath(relativePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    public bool Exists(string relativePath)
    {
        return File.Exists(GetFullPath(relativePath));
    }

    private string GetFullPath(string relativePath)
    {
        var sanitizedPath = relativePath.Replace('/', Path.DirectorySeparatorChar);
        var combinedPath = Path.GetFullPath(Path.Combine(_storageRoot, sanitizedPath));
        var storageRootPrefix = _storageRoot + Path.DirectorySeparatorChar;

        if (!string.Equals(combinedPath, _storageRoot, StringComparison.OrdinalIgnoreCase)
            && !combinedPath.StartsWith(storageRootPrefix, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Document path resolves outside configured storage root.");
        }

        return combinedPath;
    }
}