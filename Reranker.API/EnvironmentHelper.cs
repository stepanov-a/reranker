namespace Reranker.API
{
    public static class EnvironmentHelper
    {
        public static string TryGetKey(string key)
        {
            string? value = Environment.GetEnvironmentVariable(key);
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentNullException(key);
            }
            return value;
        }
    }
}