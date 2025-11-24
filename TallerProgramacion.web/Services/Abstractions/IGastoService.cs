using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface IGastoService
    {
        void Agregar(GastoModel gasto);
        List<GastoModel> ObtenerTodos();
        ResumenMensualModel ObtenerResumen(int mes, int año);
    }
}
