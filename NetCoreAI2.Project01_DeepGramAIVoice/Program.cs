
using System.Net.Http.Headers;
using System.Text.Json;

var apikey = "";
var filePath = "testtr.mp3";

if(!File.Exists(filePath))
{
    Console.WriteLine("Dosya Bulunamadı..");
    return;
}

using var client = new HttpClient();
client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", apikey);
using var filStream = File.OpenRead(filePath);

var content=new StreamContent(filStream);
content.Headers.ContentType = new MediaTypeHeaderValue("audio/mp3");

var response = await client.PostAsync("https://api.deepgram.com/v1/listen?language=tr", content);
var json = await response.Content.ReadAsStringAsync();


try
{
    var doc=JsonDocument.Parse(json);
    var transkrip=doc.RootElement.GetProperty("results").GetProperty("channels")[0].GetProperty("alternatives")[0].GetProperty("transcript").GetString();
    Console.WriteLine(transkrip);
}
catch (Exception ex)
{
    Console.WriteLine("Transkrip alınamadı..");
    Console.WriteLine(ex.Message);
    Console.WriteLine("Gelen Ynaıt:" +json);
    throw;
}


