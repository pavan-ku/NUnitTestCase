using Microsoft.Azure.Functions.Worker;
using Naava.AzureFunctions.Helper;
using Serilog;
using System.Text.Json;

namespace Naava.AzureFunctions
{
    public class UpdateLeadStatus
    {
        static string? baseUrl = Environment.GetEnvironmentVariable("baseUrl", EnvironmentVariableTarget.Process);
        private static readonly HttpClient httpClient = new HttpClient();

        public UpdateLeadStatus()
        {
        }

        [Function("UpdateLeadStatus")]
        public static async Task Run([TimerTrigger("%MyTrigger%"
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
                //Get all tenants
                // var response = await httpClient.GetAsync(baseUrl + "PatientLeadStatus/LeadNurturing");
                var response = await httpClient.PostAsync(baseUrl + "Tenant/Get", null);
                var apiResponse = await response.Content.ReadAsStringAsync();
                var jsonobject = JsonSerializer.Deserialize<APIResponse>(apiResponse);
                var tasks = new Task<HttpResponseMessage>[jsonobject.data.Count()];
                for (int i = 0; i < jsonobject.data.Count(); i++)
                {
                    var json = JsonSerializer.Serialize(jsonobject.data[i]);
                    var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                    string contentString = await content.ReadAsStringAsync();

                    tasks[i] = httpClient.PostAsync(baseUrl + "PatientLeadStatus/LeadNurturing", content);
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
}
