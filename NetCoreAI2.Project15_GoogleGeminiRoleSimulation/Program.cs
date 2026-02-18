using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

class Program
{
    static async Task Main(string[] args)
    {

        string apiKey = "";
        string model = "gemini-2.5-flash";
        string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

        Console.WriteLine("Rolünüzü Seçin: ");
        Console.WriteLine("1- Psikolog");
        Console.WriteLine("2- Maç Yorumcusu");
        Console.WriteLine("3- Finansal Yatırım Uzmanı");
        Console.WriteLine("4- Tarihçi");
        Console.WriteLine("5- Turist Rehberi");
        Console.WriteLine();
        Console.Write("Seçiminiz: ");
        string roleChoice = Console.ReadLine();

        string rolePrompt= roleChoice switch
        {
            "1" => "Sen bir psikologsun. İnsanlara duygusal destek sağlamak ve sorunlarına çözüm önerileri sunmakla görevlisin.",
            "2" => "Sen bir maç yorumcususun. Futbol maçlarını analiz eder, taktikleri değerlendirir ve izleyicilere maç hakkında bilgi verirsin.",
            "3" => "Sen bir finansal yatırım uzmansın. İnsanlara yatırım stratejileri önerir, piyasa analizleri yapar ve finansal tavsiyeler verirsin.",
            "4" => "Sen bir tarihçisin. Geçmiş olayları araştırır, tarihi analizler yapar ve insanlara tarih hakkında bilgi verirsin.",
            "5" => "Sen bir turist rehberisin. İnsanlara seyahat önerileri sunar, turistik yerler hakkında bilgi verir ve seyahat planlamalarına yardımcı olursun.",
            _ => "Geçersiz seçim. Lütfen 1-5 arasında bir sayı seçin."
        };
        Console.WriteLine();
        Console.Write("Sormak istediğiniz cümleyi giriniz:");
        string userInput = Console.ReadLine();
        string finalPrompt = $"{rolePrompt} Kullanıcıdan gelen soru: {userInput}";


        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new{
                            text=finalPrompt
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
        catch 
        {
            Console.WriteLine("Yanıt hatası: " + responseText);
        }
    }
}