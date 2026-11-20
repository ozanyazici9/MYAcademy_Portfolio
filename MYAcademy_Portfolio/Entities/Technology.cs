using System.ComponentModel.DataAnnotations;

namespace MYAcademy_Portfolio.Entities;

public class Technology : BaseEntity
{
    public int TechnologyId { get; set; }

    [Required(ErrorMessage = "Teknoloji adı boş bırakılamaz.")]
    [MaxLength(70, ErrorMessage = "Teknoloji adı en fazla 70 karakter olabilir.")]
    public string TechnologyName { get; set; } = null!;

    [Range(0, 100)]
    public int Percentage { get; set; }

    // Skill ile bire çok ilişki (çok tarafı)
    public int SkillId { get; set; }

    public Skill? Skill { get; set; }

    // Project ile çoka çok
    public ICollection<Project> Projects { get; set; } = new List<Project>();

    // Experience ile çoka çok
    public ICollection<Experience> Experiences { get; set; } = new List<Experience>();
}
