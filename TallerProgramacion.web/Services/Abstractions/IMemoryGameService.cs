using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface IMemoryGameService
    {
        List<MemoryCard> GenerateCards(int pairs);
    }
}
