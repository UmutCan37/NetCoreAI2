using System.Net.Http.Headers;

class Program
{
    static async Task Main(string[] args)
    {
        var apiKey = "";
        Console.WriteLine("Enter your context here: ");
        var context=Console.ReadLine();


        var question = Console.ReadLine();

        using(var client=new HttpClient())
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                inputs = new
                {
                    question = question,
                    context = context
                }
            };

            var json= System.Text.Json.JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://router.huggingface.co/hf-inference/models/deepset/roberta-base-squad2", content);

            var responseString = await response.Content.ReadAsStringAsync();
            var doc = System.Text.Json.JsonDocument.Parse(responseString);

            if(doc.RootElement.TryGetProperty("answer", out var answer))
            {
                Console.WriteLine(" Soru: " + question);
                Console.WriteLine(" Metin: " + context);
                Console.WriteLine(" Cevap: " + answer.GetString());
            }
            else
            {
                Console.WriteLine("Cevap Bulunamadı veya model henüz hazır değil.");
                Console.WriteLine(responseString);
            }


        }

        Console.WriteLine();


    }
}