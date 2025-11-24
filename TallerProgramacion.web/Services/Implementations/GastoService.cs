using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class GastoService : IGastoService
    {
        private static readonly List<GastoModel> _gastos = new();
        public void Agregar(GastoModel gasto)
        {
            _gastos.Add(gasto);
        }

        public ResumenMensualModel ObtenerResumen(int mes, int año)
        {
            var filtrados = _gastos
               .Where(g => g.Fecha.Month == mes && g.Fecha.Year == año)
               .ToList();

            var resumen = new ResumenMensualModel
            {
                Mes = mes,
                Año = año,
                TotalesPorCategoria = filtrados
                    .GroupBy(g => g.Categoria)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Sum(x => x.Monto)
                    )
            };

            return resumen;
        }

        public List<GastoModel> ObtenerTodos()
        {
            return _gastos.OrderByDescending(g => g.Fecha).ToList();
        }
    }
}
