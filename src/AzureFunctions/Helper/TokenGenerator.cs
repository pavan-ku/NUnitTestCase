
using Newtonsoft.Json;
using System.Text.Json.Nodes;

namespace Naava.AzureFunctions.Helper
{
    public class TokenGenerator
    {
        static string? baseUrl = Environment.GetEnvironmentVariable("baseUrl", EnvironmentVariableTarget.Process);
        public static string? Token;
        public async Task<string?> GenerateToken()
        {
            var emailId = Environment.GetEnvironmentVariable("Email", EnvironmentVariableTarget.Process);

            var password = Environment.GetEnvironmentVariable("password", EnvironmentVariableTarget.Process);

            LogIncredentials loginObj = new()
            { Email = emailId, Password = password };

            try
            {
                using (var httpClient = new HttpClient())
                {
                    var content = new StringContent(JsonConvert.SerializeObject(loginObj), System.Text.Encoding.UTF8, "application/json");

                    using (var response = await httpClient.PostAsync(baseUrl + "Authenticate/login", content))
                    {
                        var apiResponse = await response.Content.ReadAsStringAsync();
                        var jsonobject = JsonNode.Parse(apiResponse);
                        if ((int)jsonobject["statusCode"] == 200)
                        {
                            Token = jsonobject["data"]["token"].ToString();

                        }
                    }
                }
            }
            catch (Exception exp)
            {
                Console.WriteLine($"Error while generating Token: {exp.StackTrace} Time:{DateTime.Now}");
            }
            return Token;
        }
    }
}
