using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using System.Text.Json;

namespace Naava.WebAPI.Controllers.BaseController
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class NaavaControllerBase : ControllerBase
    {
        public override OkObjectResult Ok([ActionResultObjectValue] object? value)
        {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                MaxDepth = 0,
                ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var str = JsonSerializer.Serialize(value, options);
            return base.Ok(str);
        }
    }
}
