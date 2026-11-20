namespace MYAcademy_Portfolio.Entities;

public abstract class BaseEntity : IActivatable
{
    public bool IsActive { get; set; }
}
