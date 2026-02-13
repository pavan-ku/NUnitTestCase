using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface IVideoService : IService
    {
        public Task<FileDetails> DownloadFileAsync(int Id, string filename);
    }
}
