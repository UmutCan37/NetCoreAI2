using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Speech.Synthesis;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using NAudio.Wave;

class Program
{
    // HttpClient tek instance (best practice)
    private static readonly HttpClient _http = new HttpClient();

    static async Task Main(string[] args)
    {
        Environment.SetEnvironmentVariable("OPENAI_API_KEY", "");
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Welcome to the OpenAI Voice Chat Bot!");
        Console.WriteLine("API key'i Environment Variable olarak ayarla: OPENAI_API_KEY");
        Console.WriteLine("Başlamak için Enter'a bas. Çıkmak için ESC.\n");

        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Escape) break;
            if (key.Key != ConsoleKey.Enter) continue;

            string audioFilePath = "recorded.wav";

            Console.WriteLine("Konuşmaya başlayın (3 saniye kayıt)...");
            RecordAudio(audioFilePath, seconds: 3);
            Console.WriteLine("Konuşma kaydedildi. İşleniyor...");

            try
            {
                string transcription = await TranscribeAudioAsync(audioFilePath);
                Console.WriteLine($"Transcription: {transcription}");

                if (string.IsNullOrWhiteSpace(transcription))
                {
                    Console.WriteLine("Boş transkripsiyon geldi. Tekrar dene.\n");
                    continue;
                }

                string reply = await AskChatGptAsync(transcription);
                Console.WriteLine($"\nChatGPT Reply: {reply}\n");

                using var synth = new SpeechSynthesizer();
                synth.Speak(reply);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n=== HATA ===");
                Console.WriteLine(ex.Message);
                Console.WriteLine("===========\n");
            }

            Console.WriteLine("Tekrar için Enter, çıkış için ESC.\n");
        }
    }

    static void RecordAudio(string filePath, int seconds = 3)
    {
        using var recorder = new WaveInEvent();
        recorder.WaveFormat = new WaveFormat(16000, 1); // 16kHz mono (Whisper için uygun)

        using var writer = new WaveFileWriter(filePath, recorder.WaveFormat);

        recorder.DataAvailable += (s, a) =>
        {
            writer.Write(a.Buffer, 0, a.BytesRecorded);
            writer.Flush();
        };

        recorder.StartRecording();
        Thread.Sleep(seconds * 1000);
        recorder.StopRecording();
    }

    static string GetApiKey()
    {
        // Windows: setx OPENAI_API_KEY "sk-...."
        // Sonra yeni terminal aç
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new Exception("OPENAI_API_KEY environment variable bulunamadı. Önce set etmelisin.");
        return apiKey.Trim();
    }

    static async Task<string> TranscribeAudioAsync(string audioFilePath)
    {
        var apiKey = GetApiKey();

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/audio/transcriptions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        using var form = new MultipartFormDataContent();

        using var fs = System.IO.File.OpenRead(audioFilePath);
        var fileContent = new StreamContent(fs);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");

        form.Add(fileContent, "file", System.IO.Path.GetFileName(audioFilePath));
        form.Add(new StringContent("whisper-1"), "model");

        request.Content = form;

        using var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Transcription failed {(int)response.StatusCode}: {body}");

        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("text", out var textEl))
            return textEl.GetString() ?? "";

        // Beklenmeyen format
        return body;
    }

    static async Task<string> AskChatGptAsync(string userMessage)
    {
        var apiKey = GetApiKey();

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        var payload = new
        {
            model = "gpt-4o-mini",
            messages = new[]
            {
                new { role = "user", content = userMessage }
            }
        };

        request.Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json"
        );

        using var response = await _http.SendAsync(request);
        var body = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            throw new Exception($"Chat failed {(int)response.StatusCode}: {body}");

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "";
    }
}
