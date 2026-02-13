using Naava.Core.Enums;

namespace Naava.Application.Storage.Helper
{
    public record FileDetails
    {
        public string? Name { get; set; }
        public FileTypeEnum? Type { get; set; }
        public string? Format { get; set; }
        public string? Url { get; set; }
        public string Content { get; set; }
    }
}
