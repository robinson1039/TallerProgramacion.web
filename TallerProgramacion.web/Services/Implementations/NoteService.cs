using System.Xml.Linq;
using TallerProgramacion.web.Data.Entities;
using TallerProgramacion.web.Services.Abstractions;

namespace TallerProgramacion.web.Services.Implementations
{
    public class NoteService : INoteService
    {
        private static readonly List<NoteModel> _notas = new();

        public List<NoteModel> ObtenerNotas(string? filtro = null)
        {
            if (string.IsNullOrWhiteSpace(filtro))
                return _notas.OrderByDescending(n => n.FechaCreacion).ToList();

            return _notas
                .Where(n => n.Titulo.Contains(filtro, StringComparison.OrdinalIgnoreCase)
                         || n.Categoria.Contains(filtro, StringComparison.OrdinalIgnoreCase)
                         || n.Contenido.Contains(filtro, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(n => n.FechaCreacion)
                .ToList();
        }

        public NoteModel? ObtenerNotaPorId(Guid id)
        {
            return _notas.FirstOrDefault(n => n.Id == id);
        }

        public void CrearNota(NoteModel nota)
        {
            _notas.Add(nota);
        }

        public void EliminarNota(Guid id)
        {
            var nota = ObtenerNotaPorId(id);
            if (nota != null)
                _notas.Remove(nota);
        }
    }
}
