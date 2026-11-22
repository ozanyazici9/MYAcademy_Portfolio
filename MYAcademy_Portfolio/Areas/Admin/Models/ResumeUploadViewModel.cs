using System.ComponentModel.DataAnnotations;

namespace MYAcademy_Portfolio.Areas.Admin.Models;

public class ResumeUploadViewModel
{
    [Required(ErrorMessage = "Lütfen bir PDF dosyası seçin.")]
    public IFormFile File { get; set; } = null!;

    public bool MakeActive { get; set; } = true;
}