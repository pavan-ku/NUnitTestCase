using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface ISocialMediaTemplateService : IService
    {
        /// <summary>
        /// Get the SocialMediaTemplate Pdf 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Download the pdf of SocialMediaTemplate</returns>
        public Task<EntityResponseModel> GetSocialMediaTemplatePDF(int id);

    }
}
