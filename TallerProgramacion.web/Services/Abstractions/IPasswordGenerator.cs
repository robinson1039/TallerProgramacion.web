namespace TallerProgramacion.web.Services.Abstractions
{
    public interface IPasswordGenerator
    {
        string Generate(int length, bool upper, bool lower, bool digits, bool symbols);
    }
}
