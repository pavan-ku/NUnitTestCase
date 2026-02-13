using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IMarketingTemplateService : IService
    {
        /// <summary>
        /// Get the MarketingTemplate Pdf 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Download the pdf of MarketingTemplate</returns>
        public Task<EntityResponseModel> GetTemplatePDF(int id);

    }
}
