namespace TallerProgramacion.web.Data.Entities
{
    public class MemoryGameModel
    {
        public List<MemoryCard> Cards { get; set; } = new();
        public int Moves { get; set; }
    }
}
