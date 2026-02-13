namespace Naava.Application.Storage.Helper
{
    public record Document
    {
        public string? FileName { get; set; }
        public string? FileContent { get; set; }
    }
}
