using MYAcademy_Portfolio.Entities;
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_Portfolio.Areas.Admin.Models;

public class ProjectViewModel
{
    public int ProjectId { get; set; }

    [Required(ErrorMessage = "Proje adı boş bırakılamaz.")]
    [MaxLength(100, ErrorMessage = "Proje adı en fazla 100 karakter olabilir.")]
    [MinLength(3, ErrorMessage = "Proje adı en az 3 karakter olmalı.")]
    public string ProjectName { get; set; } = null!;

    public IFormFile? ImageFile { get; set; }

    [Required(ErrorMessage = "Proje açıklaması boş bırakılamaz.")]
    [MaxLength(800, ErrorMessage = "Proje açıklaması en fazla 800 karakter olabilir.")]
    [MinLength(10, ErrorMessage = "Proje açıklaması en az 10 karakter olmalı.")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Proje GitHub URL'si boş bırakılamaz.")]
    public string GithubUrl { get; set; } = null!;

    public string? LiveDemoUrl { get; set; }

    [Required(ErrorMessage = "Kategori seçilmelidir.")]
    public int CategoryId { get; set; }

    public List<int> SelectedTechnologyIds { get; set; } = new();

    public List<Category> Categories { get; set; } = new();

    public List<Technology> Technologies { get; set; } = new();

    public bool IsActive { get; set; }

    public string? StoredImageFileName { get; set; }
}