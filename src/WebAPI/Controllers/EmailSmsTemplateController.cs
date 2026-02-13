using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.EmailSmsTemplate;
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
    public class EmailSmsTemplateController : NaavaControllerBase
    {
        private readonly IEmailSmsTemplateService _emailSmsTemplateService;
        public EmailSmsTemplateController(IEmailSmsTemplateService EmailSmsService)
        {
            _emailSmsTemplateService = EmailSmsService;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAsync([FromBody] FilterCondition? filterCondition = null)
        {
            Log.Information("List of EmailSmsTemplate");
            var result = await _emailSmsTemplateService.GetAsync(filterCondition);
            return Ok(result.APIResponse);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateAsync([FromBody] EmailSmsTemplateRequest model)
        {
            Log.Information("Create EmailSmsTemplate {@model}", model);
            var result = await _emailSmsTemplateService.CreateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Update")]
        public async Task<IActionResult> UpdateAsync([FromBody] EmailSmsTemplateRequest model)
        {
            Log.Information("Update EmailSmsTemplate {@model}", model);
            var result = await _emailSmsTemplateService.UpdateAsync(model);
            return Ok(result.APIResponse);
        }

        [HttpPost("Delete")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            Log.Information("Delete EmailSmsTemplate with id {@id}", id);
            var result = await _emailSmsTemplateService.DeleteAsync(id);
            return Ok(result);
        }

        [HttpPost("GetTemplatePdf")]
        public async Task<IActionResult> GetTemplatePdf(int id)
        {
            Log.Information("List of EmailSmsTemplatePDF");
            var result = await _emailSmsTemplateService.GetTemplatePDF(id);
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
