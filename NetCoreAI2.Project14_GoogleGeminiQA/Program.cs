using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

class Program
{
    static async Task Main(string[] args)
    {

        string apiKey = "";
        string model = "gemini-2.5-flash"; 
        string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

        Console.WriteLine("Sormak istediğiniz soruyu yazın:");
        string question = Console.ReadLine();

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new{
                            text=question
                        }
                    }
                }
            }
        };
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);
        var response = await client.PostAsync(endpoint, content);
        var responseText = await response.Content.ReadAsStringAsync();

        try
        {
            var doc = JsonDocument.Parse(responseText);
            string answer = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            Console.WriteLine("Gemini Cevap: " + answer);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Yanıt çözümlemesi başarısız oldu");
            Console.WriteLine("Gelen Yanıt: " + responseText + ex);
        }

    }
}