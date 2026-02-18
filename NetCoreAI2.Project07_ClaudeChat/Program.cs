
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

class Program
{
 
    static async Task Main(string[] args)
    {
        string apiKey = "";

        Console.WriteLine("Lütfen sormak istediğiniz soruyu sorunuz: ");
        string prompt = Console.ReadLine();

        using var client = new HttpClient();
        client.BaseAddress = new Uri("https://api.anthropic.com/v1/");
        client.DefaultRequestHeaders.Add("x-api-key", apiKey);
        client.DefaultRequestHeaders.Add("anthropic-version","2023-06-01");
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        var requestBody = new
        {
            model = "claude-3-haiku-20240307",
            max_tokens = 100,
            temperature = 0.7,
            messages = new[]
            {
                new { role = "user", content =prompt }

            }
            
        };
        var jsonContent= new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

        var response =await client.PostAsync("messages", jsonContent);
        var responseString =await response.Content.ReadAsStringAsync();

        Console.WriteLine("Claude Cevabı: ");
        Console.WriteLine(responseString);
    }
}