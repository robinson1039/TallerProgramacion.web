using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class MemoryGameService : IMemoryGameService
    {
        public List<MemoryCard> GenerateCards(int pairs)
        {
            List<string> icons = new()
            {
                "🍎","🍌","🍉","🍇","🍒","🍓","🍍","🥝","🍑","🥥",
                "🐶","🐱","🐻","🐼","🐵","🦊","🐸","🐔","🐧","🐢"
            };

            icons = icons.Take(pairs).ToList();

            List<MemoryCard> cards = new();
            int id = 1;

            foreach (var icon in icons)
            {
                cards.Add(new MemoryCard { Id = id++, Icono = icon });
                cards.Add(new MemoryCard { Id = id++, Icono = icon });
            }

            // Mezclar las cartas
            return cards.OrderBy(x => Guid.NewGuid()).ToList();
        }

    }
}
