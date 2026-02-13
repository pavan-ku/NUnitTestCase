using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface IBackgroundCheckService : IService
    {
        /// <summary>
        /// Download the File of Background Check
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>returns the Downloaded file of Background Check</returns>
        public Task<FileDetails> DownloadFileAsync(int Id);
    }
}
