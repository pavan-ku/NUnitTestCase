using Microsoft.AspNetCore.Http;
using Naava.Application.Storage.Helper;

namespace Naava.Application.Storage.Interface
{
    public interface IStorageService
    {
        public Task<string> DeleteDocumentAsync(string fileName);
        public Task<FileDetails> UploadFile(IFormFile file);
        public Task<string> DowloadDocumentByUri(string Uri);
        public Task<FileDetails> UploadMultipleFiles(List<IFormFile> files);
    }
}
