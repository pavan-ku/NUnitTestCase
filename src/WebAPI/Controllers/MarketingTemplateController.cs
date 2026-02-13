using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.MarketingTemplate;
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
    public class MarketingTemplateController : NaavaControllerBase
    {
        private readonly IMarketingTemplateService _marketingTemplateService;
        public MarketingTemplateController(IMarketingTemplateService marketingTemplate)
        {
            _marketingTemplateService = marketingTemplate;

        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of MarketingTemplate");
            var result = await _marketingTemplateService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] MarketingTemplateRequest model)
        {
            Log.Information("Create MarketingTemplate {@model}", model);
            var result = await _marketingTemplateService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] MarketingTemplateRequest model)
        {
            Log.Information("Update MarketingTemplate {@model}", model);
            var result = await _marketingTemplateService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }
        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete MarketingTemplate with id {@id}", id);
            var result = await _marketingTemplateService.DeleteAsync(id);
            return Ok(result);
        }
        [HttpPost("GetTemplatePdf")]
        public async Task<IActionResult> GetTemplatePdf(int id)
        {
            Log.Information("List of MarketingTemplatePdf");
            var result = await _marketingTemplateService.GetTemplatePDF(id);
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
                return NotFound("values doesnot found!");
            }

        }

    }
}






