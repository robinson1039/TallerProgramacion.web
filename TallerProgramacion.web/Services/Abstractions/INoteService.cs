using TallerProgramacion.web.Data.Entities;

namespace TallerProgramacion.web.Services.Abstractions
{
    public interface INoteService
    {
        List<NoteModel> ObtenerNotas(string? filtro = null);
        void CrearNota(NoteModel nota);
        NoteModel? ObtenerNotaPorId(Guid id);
        void EliminarNota(Guid id);
    }
}
