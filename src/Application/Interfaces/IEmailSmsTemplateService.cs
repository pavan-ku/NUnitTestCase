using Naava.Application.DTO.EntityResponse;

namespace Naava.Application.Interfaces
{
    public interface IEmailSmsTemplateService : IService
    {
        /// <summary>
        /// Get the EmailSmsTemplate Pdf 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Download the pdf of EmailSmsTemplate</returns>
        public Task<EntityResponseModel> GetTemplatePDF(int id);

    }
}
