using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface ISupplementaryProductMasterService : IService
    {
        /// <summary>
        /// Download the File of SupplementaryProductMaster
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>returns the Downloaded file of SupplementaryProductMaster</returns>
        public Task<FileDetails> DownloadFileAsync(int Id);
        public Task<string> GetFileContentAsync(int Id, string fileName);
    }
}
