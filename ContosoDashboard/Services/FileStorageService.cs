namespace ContosoDashboard.Services;

public interface IFileStorageService
{
    Task UploadAsync(string path, Stream content, CancellationToken cancellationToken = default);
    Task<Stream> DownloadAsync(string path);
    Task DeleteAsync(string path);
}

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string root;

    public LocalFileStorageService(IWebHostEnvironment environment, IConfiguration configuration)
    {
        root = Path.GetFullPath(configuration["DocumentStorage:Root"]
            ?? Path.Combine(environment.ContentRootPath, "AppData", "uploads"));
        var webRoot = Path.GetFullPath(environment.WebRootPath);
        if (root.Equals(webRoot, StringComparison.OrdinalIgnoreCase) ||
            root.StartsWith(webRoot.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Document storage must be outside the web root.");
    }

    private string Resolve(string path)
    {
        var fullPath = Path.GetFullPath(Path.Combine(root, path));
        if (!fullPath.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Invalid document storage path.");
        return fullPath;
    }

    public async Task UploadAsync(string path, Stream content, CancellationToken cancellationToken = default)
    {
        var fullPath = Resolve(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var created = false;
        try
        {
            await using var target = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            created = true;
            await content.CopyToAsync(target, cancellationToken);
        }
        catch
        {
            if (created) File.Delete(fullPath);
            throw;
        }
    }

    public Task<Stream> DownloadAsync(string path) =>
        Task.FromResult<Stream>(new FileStream(Resolve(path), FileMode.Open, FileAccess.Read, FileShare.Read));

    public Task DeleteAsync(string path)
    {
        File.Delete(Resolve(path));
        return Task.CompletedTask;
    }
}
