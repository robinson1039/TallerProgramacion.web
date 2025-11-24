namespace TallerProgramacion.web.Data.Entities
{
    public class PasswordModel
    {
        public int Length { get; set; } = 16;
        public bool IncludeUpper { get; set; } = true;
        public bool IncludeLower { get; set; } = true;
        public bool IncludeDigits { get; set; } = true;
        public bool IncludeSymbols { get; set; } = true;
        public string Generated { get; set; } = string.Empty;
    }
}
