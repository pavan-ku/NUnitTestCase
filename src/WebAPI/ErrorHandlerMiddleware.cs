using Naava.Application.DTO.APIResponse;
using Naava.Core;
using Serilog;
using System.Net;
using System.Text.Json;

namespace Naava.WebAPI
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception error)
            {
                var response = context.Response;
                response.ContentType = "application/json";
                var message = string.Empty;
                Log.Error(message, error);
                switch (error)
                {
                    case AppException e:
                        // custom application error
                        response.StatusCode = (int)HttpStatusCode.BadRequest;
                        break;
                    case KeyNotFoundException e:
                        // not found error
                        response.StatusCode = (int)HttpStatusCode.NotFound;
                        break;
                    default:
                        // unhandled error
                        Log.Error(error, error.Message);
                        message = JsonSerializer.Serialize(new { message = error.ToString() });

                        response.StatusCode = (int)HttpStatusCode.InternalServerError;
                        break;
                }

                var result = JsonSerializer.Serialize(new APIResponse { message = string.IsNullOrEmpty(message) ? error?.Message : message, statusCode = response.StatusCode });
                await response.WriteAsync(result);
                Log.Information("Result the ErrorHandlerMiddleware", result);
            }
        }
    }
}
