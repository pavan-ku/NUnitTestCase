using Microsoft.AspNetCore.Http;

namespace Naava.Infrastructure.DTO.Email
{
    public record EmailRequest
    {
        public string[]? ToEmail { get; set; }
        public string[]? CC { get; set; }
        public string? Subject { get; set; }
        public string? TextBody { get; set; }
        public string? HtmlBody { get; set; }
        public List<IFormFile>? Attachments { get; set; }
    }
}
