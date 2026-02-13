using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface IUploadHireDocumentService : IService
    {
        public Task<FileDetails> DownloadFileAsync(int Id, string filename);

    }
}
