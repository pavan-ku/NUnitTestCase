using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface IPre_AuthorizationService : IService
    {
        /// <summary>
        /// Download the File of Pre Authorization
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>returns the Downloaded file of Pre Authorization</returns>
        public Task<FileDetails> DownloadFileAsync(int Id);
    }
}
