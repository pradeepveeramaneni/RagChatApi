using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RagChatApi.Models;
using System.Net.Http.Headers;

namespace RagChatApi.Services
{

    public interface ILlmService
    {
        Task<string> AnswerAsync(string question, string ragContext, IReadOnlyList<ChatMessageDto> history, CancellationToken ct = default);
    }


    public class GroqLlmService: ILlmService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;

        public GroqLlmService(IConfiguration cfg, IHttpClientFactory factory)
        {
            _http = factory.CreateClient(nameof(GroqLlmService));
            _apiKey = cfg["Groq:ApiKey"] ?? throw new Exception("Groq:ApiKey missing");
            _model = cfg["Groq:Model"] ?? "llama-3.1-8b-instant";
        }


        public async Task<string> AnswerAsync(string question, string ragContext, IReadOnlyList<ChatMessageDto> history, CancellationToken ct = default)
        {
            var messages = new List<object>
        {
            new { role = "system", content = "You are a RAG chatbot. Use ONLY the given document context + chat history. If not present, say you don't know." },
            new { role = "system", content = $"DOCUMENT CONTEXT:\n{ragContext}" }
        };

            foreach (var h in history)
                messages.Add(new { role = h.Role, content = h.Content });

            messages.Add(new { role = "user", content = question });

            var body = new
            {
                model = _model,
                messages,
                temperature = 0.2,
                max_tokens = 650
            };

            using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            req.Content = new StringContent(JsonConvert.SerializeObject(body));
            req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            using var resp = await _http.SendAsync(req, ct);
            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync(ct);
            var root = JObject.Parse(json);

            return (root["choices"]?[0]?["message"]?["content"]?.Value<string>() ?? "").Trim();
        }

    }
}
