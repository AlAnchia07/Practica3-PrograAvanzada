using System.ComponentModel.DataAnnotations;

namespace Practica3.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Escriba su usuario.")]
    [Display(Name = "Usuario")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba su contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Mantener la sesión iniciada")]
    public bool RememberMe { get; set; }
}
