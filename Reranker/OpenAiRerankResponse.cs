namespace Reranker
{
    public record OpenAiRerankResponse
    {
        public List<OpenAiRerankResult> Results { get; init; } = new();
    }
}