using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;


namespace TallerProgramacion.web.Services.Implementations
{
    public class TipCalculator : ITipCalculator
    {
        public TipModel Calcular(TipModel model)
        {
            if (model.TotalCuenta < 0 || model.PorcentajePropina < 0)
            {
                model.Propina = 0;
                model.TotalConPropina = model.TotalCuenta;
                return model;
            }

            model.Propina = Math.Round(model.TotalCuenta * model.PorcentajePropina / 100, 2);
            model.TotalConPropina = Math.Round(model.TotalCuenta + model.Propina, 2);

            return model;
        }
    }
}

