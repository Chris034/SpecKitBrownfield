using System.ComponentModel.DataAnnotations;

namespace ContosoDashboard.Models;

public class Document
{
    public int DocumentId { get; set; }
    [Required, MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string? Description { get; set; }
    [Required, MaxLength(100)] public string Category { get; set; } = "";
    [MaxLength(500)] public string? Tags { get; set; }
    [Required, MaxLength(255)] public string FileName { get; set; } = "";
    [Required, MaxLength(255)] public string FileType { get; set; } = "";
    [Required, MaxLength(500)] public string FilePath { get; set; } = "";
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; }
    public int UserId { get; set; }
    public int? ProjectId { get; set; }
    public Project? Project { get; set; }
}
