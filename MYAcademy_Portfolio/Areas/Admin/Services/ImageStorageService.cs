using MYAcademy_Portfolio.Areas.Admin.Services.Interfaces;
using MYAcademy_Portfolio.Areas.Admin.Services.ServiceResults;

namespace MYAcademy_Portfolio.Areas.Admin.Services;

public class ImageStorageService : IImageStorageService
{
    private const long MaxFileSize = 5 * 1024 * 1024;
    private readonly IWebHostEnvironment _env;

    public ImageStorageService(IWebHostEnvironment env) => _env = env;

    public async Task<ImageSaveResult> SaveAsync(IFormFile file, string subFolder, CancellationToken ct = default)
    {
        if (file is null || file.Length == 0 || file.Length > MaxFileSize)
            return new(false, null, "Dosya boş olamaz ve en fazla 5 MB olabilir.");

        var ext = await DetectExtensionAsync(file, ct);
        if (ext is null)
            return new(false, null, "Sadece JPG, PNG, WEBP veya GIF yükleyebilirsiniz.");

        var folder = Path.Combine(_env.WebRootPath, subFolder);
        Directory.CreateDirectory(folder);

        var storedName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(folder, storedName);

        await using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream, ct);
        }

        return new(true, storedName, null);
    }

    public void Delete(string subFolder, string storedFileName)
    {
        var path = Path.Combine(_env.WebRootPath, subFolder, Path.GetFileName(storedFileName));
        if (File.Exists(path)) File.Delete(path);
    }

    // Uzantıya değil, dosyanın ilk byte'larına (magic bytes) bakar
    private static async Task<string?> DetectExtensionAsync(IFormFile file, CancellationToken ct)
    {
        var h = new byte[12];
        await using var s = file.OpenReadStream();
        var read = await s.ReadAsync(h.AsMemory(0, 12), ct);
        if (read < 12) return null;

        if (h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF) return ".jpg";

        if (h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47) return ".png";

        if (h[0] == 'G' && h[1] == 'I' && h[2] == 'F' && h[3] == '8') return ".gif";

        if (h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F' &&
            h[8] == 'W' && h[9] == 'E' && h[10] == 'B' && h[11] == 'P') return ".webp";

        return null;
    }
}
