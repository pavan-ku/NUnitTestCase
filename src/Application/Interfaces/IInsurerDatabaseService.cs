using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface IInsurerDatabaseService : IService
    {
        /// <summary>
        /// Download the file of Insurance Database
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>Download the File of InsurerDatabase</returns>
        public Task<FileDetails> DownloadFileAsync(int Id);
    }
}
