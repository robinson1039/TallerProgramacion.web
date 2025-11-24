using System.ComponentModel.DataAnnotations;

namespace TallerProgramacion.web.DTOs
{
    public class TaskDTO
    {
        public Guid Id { get; set; }
        [Display(Name = "Descripcion")]
        [Required(ErrorMessage = "El campo {0} es requerido.")]
        public string Descripcion { get; set; } = string.Empty;
        [Display(Name = "Estado")]
        public bool Status { get; set; }
    }
}
