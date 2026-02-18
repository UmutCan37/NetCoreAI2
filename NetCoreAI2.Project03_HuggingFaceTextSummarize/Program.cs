using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

var apiKey = "";
var inputText=Console.ReadLine();


var reguestData = new
{
    inputs = inputText,
};

var json=JsonSerializer.Serialize(reguestData);
var content = new StringContent(json, Encoding.UTF8, "application/json");

using var client = new HttpClient();
client.DefaultRequestHeaders.Authorization=new AuthenticationHeaderValue("Bearer", apiKey);

var response = await client.PostAsync("https://router.huggingface.co/hf-inference/models/sshleifer/distilbart-cnn-12-6", content);
var responseContent = await response.Content.ReadAsStringAsync();

Console.WriteLine("Metin Özeti:");
Console.WriteLine(responseContent);
