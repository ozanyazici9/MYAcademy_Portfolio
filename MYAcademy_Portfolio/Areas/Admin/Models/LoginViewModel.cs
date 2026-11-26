using System.ComponentModel.DataAnnotations;

namespace MYAcademy_Portfolio.Areas.Admin.Models;

public record LoginViewModel
{
    [Required(ErrorMessage = "Lütfen email adresi girin")]
    [EmailAddress(ErrorMessage = "Lütfen geçerli bir email adresi girin")]
    public string? Email { get; init; }

    [Required(ErrorMessage = "Lütfen şifre girin")]
    [DataType(DataType.Password)]
    [MinLength(8, ErrorMessage = "Sifre en az 8 karakter olmalıdır")]
    public string? Password { get; init; }

    public bool RememberMe { get; init; }
}