using MYAcademy_Portfolio.Areas.Admin.Services.ServiceResults;

namespace MYAcademy_Portfolio.Areas.Admin.Services.Interfaces;

public interface IImageStorageService
{
    Task<ImageSaveResult> SaveAsync(IFormFile file, string subFolder, CancellationToken ct = default);
    void Delete(string subFolder, string storedFileName);
}
