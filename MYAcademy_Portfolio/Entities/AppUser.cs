using Microsoft.AspNetCore.Identity;

namespace MYAcademy_Portfolio.Entities;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
}
