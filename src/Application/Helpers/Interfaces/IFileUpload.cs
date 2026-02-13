using Microsoft.AspNetCore.Http;

namespace Naava.Application.Helpers.Interfaces
{
    public interface IFileUpload
    {
        void UplaodFileAsync(IFormFile file, string path);
    }
}
