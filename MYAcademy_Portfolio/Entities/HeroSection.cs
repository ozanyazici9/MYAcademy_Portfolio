namespace MYAcademy_Portfolio.Entities;

public class HeroSection : BaseEntity
{
    public int HeroSectionId { get; set; }

    public string Title { get; set; } = null!;

    public string SubTitle { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string OriginalImageFileName { get; set; } = null!; // "foto.png" (ekranda göstermek için)

    public string StoredImageFileName { get; set; } = null!;   // "3f9a...c1.png" (diskteki gerçek ad)
}