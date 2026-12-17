using ContosoDashboard.Data;
using ContosoDashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace ContosoDashboard.Services;

public sealed record DocumentUpload(string Title, string Category, string? Description,
    string? Tags, int? ProjectId, string FileName, string ContentType, long Size);

public sealed class DocumentService
{
    public const long MaxFileSize = 25L * 1024 * 1024;
    public static readonly string[] Categories =
        ["Project Documents", "Team Resources", "Personal Files", "Reports", "Presentations", "Other"];
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".jpg", ".jpeg", ".png" };

    private readonly ApplicationDbContext context;
    private readonly IProjectService projects;
    private readonly IFileStorageService storage;
    private readonly ILogger<DocumentService> logger;

    public DocumentService(ApplicationDbContext context, IProjectService projects,
        IFileStorageService storage, ILogger<DocumentService> logger)
    {
        this.context = context;
        this.projects = projects;
        this.storage = storage;
        this.logger = logger;
    }

    public async Task UploadAsync(int userId, DocumentUpload input, Stream content)
    {
        if (userId <= 0) throw new UnauthorizedAccessException("Sign in to upload documents.");
        if (string.IsNullOrWhiteSpace(input.Title) || input.Title.Trim().Length > 200)
            throw new ArgumentException("Title is required and must be at most 200 characters.");
        if (!Categories.Contains(input.Category)) throw new ArgumentException("Select a valid category.");
        if (input.Description?.Length > 2000 || input.Tags?.Length > 500)
            throw new ArgumentException("Description or tags are too long.");
        if (input.Size <= 0 || input.Size > MaxFileSize)
            throw new ArgumentException("Files must be non-empty and no larger than 25 MiB.");
        var name = Path.GetFileName(input.FileName.Replace('\\', '/'));
        var extension = Path.GetExtension(name);
        if (name.Length > 255 || !Extensions.Contains(extension))
            throw new ArgumentException("Unsupported file type or filename.");
        if (input.ContentType.Length > 255) throw new ArgumentException("File type is too long.");
        if (input.ProjectId is int projectId &&
            await projects.GetProjectByIdAsync(projectId, userId) is null)
            throw new UnauthorizedAccessException("You do not have access to that project.");
        if (!content.CanSeek || content.Position != 0 || content.Length != input.Size)
            throw new ArgumentException("The file size does not match the uploaded content.");

        var path = Path.Combine(userId.ToString(), input.ProjectId?.ToString() ?? "personal",
            Guid.NewGuid().ToString("N") + extension.ToLowerInvariant());
        await storage.UploadAsync(path, content);
        var document = new Document
        {
            Title = input.Title.Trim(), Category = input.Category, Description = input.Description,
            Tags = input.Tags, ProjectId = input.ProjectId, UserId = userId,
            FileName = name, FileType = string.IsNullOrWhiteSpace(input.ContentType)
                ? "application/octet-stream" : input.ContentType,
            FilePath = path, FileSize = input.Size, UploadedAt = DateTime.UtcNow
        };
        try
        {
            context.Documents.Add(document);
            await context.SaveChangesAsync();
        }
        catch
        {
            if (context.Entry(document).State != EntityState.Detached)
                context.Entry(document).State = EntityState.Detached;
            try { await storage.DeleteAsync(path); }
            catch (Exception ex) { logger.LogError(ex, "Failed to clean up document file {Path}", path); }
            throw;
        }
    }

    public Task<List<Document>> GetOwnAsync(int userId) =>
        context.Documents.AsNoTracking().Include(d => d.Project)
            .Where(d => d.UserId == userId).OrderByDescending(d => d.UploadedAt).ToListAsync();

    public async Task<(Document Document, Stream Content)?> DownloadAsync(int id, int userId)
    {
        var document = await context.Documents.AsNoTracking()
            .FirstOrDefaultAsync(d => d.DocumentId == id && d.UserId == userId);
        if (document is null || (document.ProjectId is int projectId &&
            await projects.GetProjectByIdAsync(projectId, userId) is null)) return null;
        return (document, await storage.DownloadAsync(document.FilePath));
    }
}
