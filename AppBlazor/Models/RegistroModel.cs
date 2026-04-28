using System.ComponentModel.DataAnnotations;

public class RegistroModel
{
    [Required(ErrorMessage = "Nombre obligatorio")]
    public string Nombre { get; set; }

    [Required]
    [EmailAddress(ErrorMessage = "Correo inválido")]
    public string Correo { get; set; }
}