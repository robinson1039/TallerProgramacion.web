namespace TallerProgramacion.web.DTOs
{
    public class ToggleTaskListStatusDTO
    {
        public Guid Id { get; set; }   // Id 

        public bool Status { get; set; }  // Nuevo estado (true = activo, false = inactivo)
    }
}
