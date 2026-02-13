using Naava.Application.Storage.Helper;

namespace Naava.Application.Interfaces
{
    public interface IAssignTaskService : IService
    {
        /// <summary>
        /// Download the File
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>Download the file of Assign Task</returns>
        public Task<FileDetails> DownloadAsync(int Id);
        public Task<string> GetFileContentAsync(int Id, string fileName);
    }
}
