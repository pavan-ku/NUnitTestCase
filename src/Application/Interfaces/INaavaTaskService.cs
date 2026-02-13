using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface INaavaTaskService : IService
    {
        public Task<FileDetails> DownloadFileAsync(int Id, string filename);
        public Task<string> GetFileContentAsync(int Id, string fileName);
    }
}
