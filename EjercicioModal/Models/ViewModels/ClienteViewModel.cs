using System.ComponentModel.DataAnnotations;

namespace EjercicioModal.Models.ViewModels;

public class ClienteViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio")]
    public string Nombre { get; set; }  
    public string Apellido { get; set; }
    public int Telefono { get; set; }
    [Required(ErrorMessage = "La dirección es obligatoria")]
    public int Edad { get; set; }
}