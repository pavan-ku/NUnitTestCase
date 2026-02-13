using Microsoft.AspNetCore.Http;
using Naava.Application.Helpers.Interfaces;
using Serilog;

namespace Naava.Application.Helpers
{
    public class FileUploadHelper : IFileUpload
    {
        public async void UplaodFileAsync(IFormFile file, string path)
        {
            var fileName = string.Empty;
            if (file != null)
            {
                var extension = Path.GetExtension(file.FileName).ToLower();
                fileName = Path.GetFileNameWithoutExtension(file?.FileName);
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                DateTime now = DateTime.UtcNow;
                var filename = fileName + extension;
                Log.Information($"FileName : {filename}");
                var fullPath = Path.Combine(path, filename);
                using (var fileStream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
                Log.Information($"Uploaded file: {fullPath}");
            }
        }
    }
}
