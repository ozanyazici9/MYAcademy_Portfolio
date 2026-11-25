namespace MYAcademy_Portfolio.Entities;

public class Project : BaseEntity
{
    public int ProjectId { get; set; }

    public string ProjectName { get; set; } = null!;

    public string OriginalImageFileName { get; set; } // "Ozan_CV_2026.pdf" (ekranda göstermek için)

    public string StoredImageFileName { get; set; }    // "3f9a...c1.pdf" (diskteki gerçek ad)

    public string Description { get; set; } = null!;

    public string GithubUrl { get; set; } = null!;

    public string? LiveDemoUrl { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public ICollection<Technology> Technologies { get; set; } = new List<Technology>();
}