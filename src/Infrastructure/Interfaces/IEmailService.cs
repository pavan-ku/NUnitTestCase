using Naava.Infrastructure.DTO.Email;

namespace Naava.Infrastructure.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendEmailAsync(EmailRequest mailRequest, Dictionary<string, string>? imageDict);
    }
}
