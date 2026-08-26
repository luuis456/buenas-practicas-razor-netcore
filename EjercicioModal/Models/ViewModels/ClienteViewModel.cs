using System.ComponentModel.DataAnnotations;

namespace EjercicioModal.Models.ViewModels;

public class ClienteViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; }

    [Required(ErrorMessage = "El apellido es obligatorio")]
    public string Apellido { get; set; }

    [Required(ErrorMessage = "El teléfono es obligatorio")]
    public string Telefono { get; set; }

    [Required(ErrorMessage = "La edad es obligatoria")]
    public int? Edad { get; set; }
}