using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class ReservaService : IReservaService
    {
        private static readonly List<ReservaModel> _reservas = new();
        public void CrearReserva(ReservaModel reserva)
        {
            _reservas.Add(reserva); ;
        }

        public bool ExisteDisponibilidad(DateTime fecha)
        {
            return !_reservas.Any(r => r.Fecha == fecha);
        }

        public List<ReservaModel> ObtenerReservas()
        {
            return _reservas.OrderBy(r => r.Fecha).ToList();
        }
    }
}
