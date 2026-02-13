using Naava.Application.DTO.Auditable;
using Naava.Application.DTO.EntityResponse;
using Naava.Application.DTO.InsuranceBasicDetail;


namespace Naava.Application.Interfaces
{
    public interface IInsuranceBasicDetailService : IService
    {
        /// <summary>
        /// updating or creating existing record of Insurance Basic Detail
        /// </summary>
        /// <param name="request"></param>
        /// <returns>returns updated or Created record of Insurance Basic Detail</returns>
        Task<EntityResponseModel> UpsertAsync(IAuditableRequest request);
        /// <summary>
        /// getting the content of files
        /// </summary>
        /// <param name="Id"></param>

        /// <returns>returns the files content</returns>
        Task<List<FileContent>> GetFileContentAsync(int Id);

    }
}
