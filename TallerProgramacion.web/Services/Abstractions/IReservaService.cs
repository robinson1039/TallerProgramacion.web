using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface IReservaService
    {
        List<ReservaModel> ObtenerReservas();
        bool ExisteDisponibilidad(DateTime fecha);
        void CrearReserva(ReservaModel reserva);
    }
}
