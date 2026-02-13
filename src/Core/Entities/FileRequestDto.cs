using Microsoft.AspNetCore.Http;
using Naava.Core.Enums;

namespace Naava.Core.Entities
{
    public class FileRequestDto
    {
        public IFormFile? formFile { get; set; }
        public FileTypeEnum? type
        {
            get; set;
        }
    }
    public record FileName
    {
        public string Content { get; set; }
        public string? Name { get; set; }
        public string? Format { get; set; }
    }
    public record HireFile
    {
        public string Name { get; set; }
    }
}
