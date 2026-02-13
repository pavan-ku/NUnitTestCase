using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.SocialMediatemplate;
using Naava.Application.Interfaces;
using Naava.Common;
using Naava.WebAPI.Controllers.BaseController;
using PdfSharpCore;
using PdfSharpCore.Pdf;
using Serilog;
using TheArtOfDev.HtmlRenderer.PdfSharp;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialMediaTemplateController : NaavaControllerBase
    {
        private readonly ISocialMediaTemplateService _socialMediaTemplateService;
        public SocialMediaTemplateController(ISocialMediaTemplateService socialMediaTemplate)
        {
            _socialMediaTemplateService = socialMediaTemplate;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of SocialMediaTemplate {@Get}", filterCondition);
            var result = await _socialMediaTemplateService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] SocialmediaTemplateRequest model)
        {
            Log.Information("Creating new SocialMediaTemplate {@model}", model);
            var result = await _socialMediaTemplateService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] SocialmediaTemplateRequest model)
        {
            Log.Information("Updating SocialMediaTemplate {@model}", model);
            var result = await _socialMediaTemplateService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Deleting the SocialMediaTemplate with id {@id}", id);
            var result = await _socialMediaTemplateService.DeleteAsync(id);
            return Ok(result);
        }
        [HttpPost("GetTemplatePdf")]
        public async Task<IActionResult> GetTemplatePdf(int id)
        {
            Log.Information("List of EmailSmsTemplatePDF");
            var result = await _socialMediaTemplateService.GetSocialMediaTemplatePDF(id);
            var dataForPdfGeneration = result.EntityResponse;
            if (dataForPdfGeneration != null)
            {
                var document = new PdfDocument();
                PdfGenerator.AddPdfPages(document, (string)dataForPdfGeneration, PageSize.A4);
                byte[] response = null;
                using MemoryStream memoryStream = new MemoryStream();
                {
                    document.Save(memoryStream);
                    response = memoryStream.ToArray();
                }
                string Filename = $"{id}.pdf";
                return File(response, "application/pdf", Filename);

            }
            else
            {
                return NotFound("Values not found! Please try again");
            }

        }

    }
}
