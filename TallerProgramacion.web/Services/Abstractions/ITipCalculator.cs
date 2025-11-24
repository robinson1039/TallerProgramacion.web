using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface ITipCalculator
    {
        TipModel Calcular(TipModel model);
    }
}
