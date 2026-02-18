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

        string context= "Sen bir yapay zeka asistanısın. Kullanıcının fikrine göre içerik üretmesine yardım edeceksin fikri adlıktan sonra kullancıya doğru sorular sorarak onu yönlendirceksin ve sonunda içerik planını çıkaracaksın.";
        Console.WriteLine("Fikrinizi Giriniz: ");

        string userInput = Console.ReadLine();

        string userPrompt=$"{context} Kullanıcıdan gelen soru: {userInput} Şimdi adım adım sorular sormaya başla:";

        for(int i= 0; i < 5; i++)
        {
            string question=await SendToGemini(apiKey,endpoint, userPrompt);
            Console.WriteLine($"Gemini'nin Sorusu: {question}");

            Console.WriteLine("Sen: ");
            string answer = Console.ReadLine();

            userPrompt += $"Gemini'nin Sorusu: {question} Kullanıcının Cevabı: {answer} Şimdi sıradaki soruyu sor:";
        }
        string finalPrompt = $"{context} Kullanıcıdan gelen soru: {userInput} Kullanıcının verdiği cevaplar: {userPrompt} Şimdi bu bilgilere göre içerik planını çıkar:";
        string finalOutpu=await SendToGemini(apiKey, endpoint, finalPrompt);

        Console.WriteLine($"Gemini'nin İçerik Planı: {finalOutpu}");
    }
    static async Task<string> SendToGemini(string apiKey, string endpoint, string prompt)
    {
        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new{
                            text=prompt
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
        var responseString = await response.Content.ReadAsStringAsync();
        try
        {
            var doc = JsonDocument.Parse(responseString);
            return doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

        }
        catch 
        {

            return "Gemini'den cevap alınamadı.";
        }
    }
}