using ContosoDashboard.Data;
using ContosoDashboard.Models;
using ContosoDashboard.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ContosoDashboard.Tests;

public class DocumentServiceTests
{
    private static ApplicationDbContext NewContext() => new(
        new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    private static DocumentUpload Upload(string name = "report.pdf", long size = 3, int? project = null) =>
        new("Report", "Personal Files", null, null, project, name, "application/pdf", size);

    [Fact]
    public async Task Valid_upload_is_listed_only_for_owner_and_can_be_downloaded()
    {
        await using var db = NewContext();
        var storage = new MemoryStorage();
        var service = new DocumentService(db, new ProjectService(db), storage, NullLogger<DocumentService>.Instance);
        await service.UploadAsync(4, Upload(), new MemoryStream([1, 2, 3]));
        var document = Assert.Single(await service.GetOwnAsync(4));
        Assert.Empty(await service.GetOwnAsync(3));
        Assert.Null(await service.DownloadAsync(document.DocumentId, 3));
        var download = await service.DownloadAsync(document.DocumentId, 4);
        Assert.NotNull(download);
        await using var content = download.Value.Content;
        Assert.Equal(1, content.ReadByte());
        Assert.DoesNotContain("report.pdf", document.FilePath);
    }

    [Theory]
    [InlineData("file.exe", 3)]
    [InlineData("file.pdf", 0)]
    [InlineData("file.pdf", 26214401)]
    public async Task Invalid_files_are_rejected_before_storage(string name, long size)
    {
        await using var db = NewContext();
        var storage = new MemoryStorage();
        var service = new DocumentService(db, new ProjectService(db), storage, NullLogger<DocumentService>.Instance);
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.UploadAsync(4, Upload(name, size), new MemoryStream([1, 2, 3])));
        Assert.Empty(storage.Files);
        Assert.Empty(await db.Documents.ToListAsync());
    }

    [Fact]
    public async Task Unauthorized_project_is_rejected_before_storage()
    {
        await using var db = NewContext();
        var storage = new MemoryStorage();
        var service = new DocumentService(db, new ProjectService(db), storage, NullLogger<DocumentService>.Instance);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.UploadAsync(4, Upload(project: 999), new MemoryStream([1, 2, 3])));
        Assert.Empty(storage.Files);
    }

    [Fact]
    public async Task Project_owner_loses_download_access_after_membership_removed()
    {
        await using var db = NewContext();
        await db.Database.EnsureCreatedAsync();
        var storage = new MemoryStorage();
        var service = new DocumentService(db, new ProjectService(db), storage, NullLogger<DocumentService>.Instance);
        await service.UploadAsync(4, Upload(project: 1), new MemoryStream([1, 2, 3]));
        var document = Assert.Single(await service.GetOwnAsync(4));
        var permitted = await service.DownloadAsync(document.DocumentId, 4);
        Assert.NotNull(permitted);
        await permitted.Value.Content.DisposeAsync();
        db.ProjectMembers.Remove(await db.ProjectMembers.SingleAsync(m => m.UserId == 4 && m.ProjectId == 1));
        await db.SaveChangesAsync();
        Assert.Null(await service.DownloadAsync(document.DocumentId, 4));
    }

    [Fact]
    public async Task Failed_metadata_save_removes_uploaded_file()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new FailingContext(options);
        var storage = new MemoryStorage();
        var service = new DocumentService(db, new ProjectService(db), storage, NullLogger<DocumentService>.Instance);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.UploadAsync(4, Upload(), new MemoryStream([1, 2, 3])));
        Assert.Empty(storage.Files);
    }

    private sealed class FailingContext(DbContextOptions<ApplicationDbContext> options) : ApplicationDbContext(options)
    {
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Simulated database failure");
    }

    private sealed class MemoryStorage : IFileStorageService
    {
        public Dictionary<string, byte[]> Files { get; } = new();
        public async Task UploadAsync(string path, Stream content, CancellationToken cancellationToken = default)
        {
            using var memory = new MemoryStream();
            await content.CopyToAsync(memory, cancellationToken);
            Files.Add(path, memory.ToArray());
        }
        public Task<Stream> DownloadAsync(string path) => Task.FromResult<Stream>(new MemoryStream(Files[path]));
        public Task DeleteAsync(string path) { Files.Remove(path); return Task.CompletedTask; }
    }
}
