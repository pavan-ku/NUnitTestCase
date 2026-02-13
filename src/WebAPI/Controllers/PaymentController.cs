using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Naava.Application.DTO.AzureFunction;
using Naava.Application.DTO.Payment;
using Naava.Application.Interfaces;
using Naava.WebAPI.Controllers.BaseController;

namespace Naava.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : NaavaControllerBase
    {
        private readonly IPaymentService _paymentGatewayService;
        public PaymentController(IPaymentService paymentGatewayService)
        {
            _paymentGatewayService = paymentGatewayService;

        }

        [HttpPost("GetSessiontoken")]
        public async Task<IActionResult> GetAsync([FromBody] PaymentRequest model)
        {
            var result = await _paymentGatewayService.GetSessionToken(model);
            return Ok(result.APIResponse);
        }

        [AllowAnonymous]
        [HttpPost("DeclineResponse")]
        public async Task<IActionResult> ResponseAsync([FromForm] DeclineRequest model)
        {
            var result = await _paymentGatewayService.GatewayDeclineResponse(model);
            return new ContentResult
            {
                Content = result,
                ContentType = "text/html",
            };
        }
        [AllowAnonymous]
        [HttpPost("CancelResponse")]
        public async Task<IActionResult> CancelResponseAsync([FromForm] CancelRequest model)
        {
            var result = await _paymentGatewayService.GatewayCancelResponse(model);
            return new ContentResult
            {
                Content = result,
                ContentType = "text/html",
            };
        }

        [AllowAnonymous]
        [HttpPost("RedirectResponse")]
        public async Task<IActionResult> RedirectResponseAsync([FromForm] SuccessRequest model)
        {
            var result = await _paymentGatewayService.GatewayRedirectResponse(model);
            return new ContentResult
            {
                Content = result,
                ContentType = "text/html",
            };
        }
        [HttpPost("CheckTimeout")]
        public async Task<IActionResult> CheckTimeoutAsync([FromBody] TenantIdRequest model)
        {
            var result = await _paymentGatewayService.CheckTimeOut(model);
            return Ok(result.APIResponse);
        }
    }
}
