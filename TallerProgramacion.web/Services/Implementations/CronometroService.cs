using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class CronometroService : ICronometroService
    {
        public string FormatearTiempo(long ms)
        {
            var hours = ms / 3600000;
            var minutes = (ms % 3600000) / 60000;
            var seconds = (ms % 60000) / 1000;
            var milliseconds = (ms % 1000) / 10;

            return $"{hours:D2}:{minutes:D2}:{seconds:D2}.{milliseconds:D2}";
        }
    }
}
