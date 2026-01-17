namespace Reranker
{
    public record OpenAiRerankRequest
    {
        public string Model { get; init; } = "";
        public string Query { get; init; } = "";
        public List<string> Documents { get; init; } = new();
    }
}