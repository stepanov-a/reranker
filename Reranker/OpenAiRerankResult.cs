namespace Reranker
{
    public record OpenAiRerankResult
    {
        public int Index { get; init; }

        public double RelevanceScore { get; init; }
    }
}