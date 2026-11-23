namespace MYAcademy_Portfolio.Entities;

public class Resume : BaseEntity
{
    public int Id { get; set; }
    public string OriginalFileName { get; set; }  // "Ozan_CV_2026.pdf" (ekranda göstermek için)
    public string StoredFileName { get; set; }    // "3f9a...c1.pdf" (diskteki gerçek ad)
    public DateTime UploadedAt { get; set; }
}