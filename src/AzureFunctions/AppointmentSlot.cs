using Microsoft.Azure.Functions.Worker;
using Naava.AzureFunctions.Helper;
using Serilog;
using System.Text.Json;

namespace Naava.AzureFunctions
{
    public class AppointmentSlot
    {
        static string? baseUrl = Environment.GetEnvironmentVariable("baseUrl", EnvironmentVariableTarget.Process);
        private static readonly HttpClient httpClient = new HttpClient();

        public AppointmentSlot()
        {
        }

        [Function("AppointmentSlot")]
        public static async Task Run([TimerTrigger("%AppointmentSlotTrigger%"
            #if DEBUG
            ,
            RunOnStartup = true
            #endif
            )] TimerInfo myTimer)
        {
            try
            {
                TokenGenerator tokenGenerator = new TokenGenerator();
                var Token = await tokenGenerator.GenerateToken();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {Token}");
                var response = await httpClient.PostAsync(baseUrl + "Tenant/Get", null);
                var apiResponse = await response.Content.ReadAsStringAsync();
                var jsonobject = JsonSerializer.Deserialize<APIResponses>(apiResponse);
                var tasks = new Task<HttpResponseMessage>[jsonobject.data.Count()];
                for (int i = 0; i < jsonobject.data.Count(); i++)
                {
                    var json = JsonSerializer.Serialize(jsonobject.data[i]);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                    string contentString = await content.ReadAsStringAsync();

                    tasks[i] = httpClient.PostAsync(baseUrl + "AppointmentSlots/AppointmentTimeTrigger",
                    content);
                }
                var result = await Task.WhenAll(tasks);
                Log.Information("Response", result);

            }
            catch (Exception exp)
            {
                Console.WriteLine($"Error while generating Token: {exp.StackTrace} Time:{DateTime.Now}");
            }
        }
    }

    public record APIResponses
    {
        public int statusCode { get; set; }
        public List<TenantDetails>? data { get; set; }
    }

    public record TenantDetails
    {
        public Guid tenantId { get; set; }
    }
}
