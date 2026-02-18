using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using UglyToad.PdfPig;

class Program
{
    static async Task Main(string[] args)
    {
        string pdfPath = "C:\\Users\\umutc\\source\\repos\\NetCoreAI2\\NetCoreAI2.Project08_ClaudePdf\\kitap.pdf";
        string apiKey = "";

        if(!File.Exists(pdfPath))
        {
            Console.WriteLine("PDF dosyası bulunamadı: ");
            return;
        }
        string pdfText = "";
        using(var document=PdfDocument.Open(pdfPath))
        {
            foreach (var page in document.GetPages())
            {
                pdfText += page.Text+ "\n";

            }
        }

        string prompt = $"Bu  metni detaylıca özetle: {pdfText}";

        using(var client= new HttpClient())
        {
            client.BaseAddress = new Uri("https://api.anthropic.com/");
            client.DefaultRequestHeaders.Add("x-api-key", apiKey);
            client.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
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
            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("v1/messages", jsonContent);
            var responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Claude Cevabı: ");
            Console.WriteLine(responseString);
        }


    }
}
