using System.Text;
using System.Text.Json;

namespace Reranker.API
{
    public class Program
    {

        static string BuildPrompt(string query, List<string> docs)
        {
            var sb = new StringBuilder();

            sb.AppendLine("You are a ranking system.");
            sb.AppendLine("Rank passages by relevance to the query.");
            sb.AppendLine("Return ONLY valid JSON:");
            sb.AppendLine("[{\"index\":0,\"score\":0.9},{\"index\":1,\"score\":0.2}]");
            sb.AppendLine();
            sb.AppendLine($"Query: {query}");
            sb.AppendLine();
            sb.AppendLine("Passages:");

            for (int i = 0; i < docs.Count; i++)
                sb.AppendLine($"{i}. {docs[i]}");

            return sb.ToString();
        }


        static List<(int Index, double Score)> ParseRanking(string text, int count)
        {
            try
            {
                var s = text.IndexOf('[');
                var e = text.LastIndexOf(']');
                if (s < 0 || e < 0) throw new Exception();

                var json = text.Substring(s, e - s + 1);

                var arr = JsonSerializer.Deserialize<List<RerankTmp>>(json)!;
                return arr.Select(x => (x.Index, x.Score)).ToList();
            }
            catch
            {
                return Enumerable.Range(0, count)
                    .Select(i => (i, 1.0 - i * 0.01))
                    .ToList();
            }
        }
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddHttpClient();
            var app = builder.Build();

            string modelName = EnvironmentHelper.TryGetKey("MODEL_NAME");
            string modelServiceUrl = EnvironmentHelper.TryGetKey("MODEL_SERVICE_URL"); //"http://localhost:11434/api/generate"

            app.MapPost("/v1/rerank", async (OpenAiRerankRequest req, IHttpClientFactory factory) =>
            {
                var client = factory.CreateClient();

                var prompt = BuildPrompt(req.Query, req.Documents);

                var ollamaRequest = new
                {
                    model = modelName, //"qwen2.5:14b",
                    prompt = prompt,
                    stream = false
                };

                var resp = await client.PostAsJsonAsync(
                    modelServiceUrl,
                    ollamaRequest
                );

                resp.EnsureSuccessStatusCode();

                var raw = await resp.Content.ReadAsStringAsync();
                var ollama = JsonSerializer.Deserialize<OllamaResponse>(raw)!;

                var ranked = ParseRanking(ollama.response, req.Documents.Count);

                return Results.Ok(new OpenAiRerankResponse
                {
                    Results = ranked.Select(r => new OpenAiRerankResult
                    {
                        Index = r.Index,
                        RelevanceScore = r.Score
                    }).ToList()
                });
            });

            app.Run();
        }
    }
}