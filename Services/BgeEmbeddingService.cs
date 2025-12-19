using CsvHelper;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;

namespace RagChatApi.Services
{

    public interface IEmbeddingService
    {
        Task<float[]> EmbedAsync(string text, CancellationToken ct = default);
    }
    public class BgeEmbeddingService:IEmbeddingService
    {

        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _model;

        public BgeEmbeddingService(IConfiguration cfg, IHttpClientFactory factory)
        {
            _http = factory.CreateClient(nameof(BgeEmbeddingService));
            _apiKey = cfg["HuggingFace:ApiKey"] ?? throw new Exception("HuggingFace:ApiKey missing");
            _model = cfg["HuggingFace:EmbeddingModel"] ?? "BAAI/bge-small-en";
        }

        public async Task<float[]> EmbedAsync(string text, CancellationToken ct = default)
        {
            var url = $"https://router.huggingface.co/hf-inference/models/{_model}";
            var payload = new { inputs = text };
            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            req.Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(payload));
            req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

            var resp = await _http.SendAsync(req, ct);
            resp.EnsureSuccessStatusCode();

            var json = await resp.Content.ReadAsStringAsync(ct);


            Console.WriteLine("RAW EMBEDDING JSON = " + json);

            //var arr = JArray.Parse(json);
            //var inner = arr[0];
            //return inner.Select(x => (float)x.Value<double>()).ToArray();
        

        var arr = JArray.Parse(json);

            var emb = arr.Select(v => (float)v.Value<double>()).ToArray();

            if (emb.Length == 0)
                throw new Exception("❌ Empty embedding returned!");

            return emb;



        }


    }
}
