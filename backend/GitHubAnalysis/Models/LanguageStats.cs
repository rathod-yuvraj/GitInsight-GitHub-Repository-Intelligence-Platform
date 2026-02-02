namespace GitHubAnalysis.Models
{
    /// <summary>
    /// Value object representing language usage in a repository.
    /// </summary>
    public sealed class LanguageStats
    {
        public string Name { get; }
        public long Bytes { get; }
        public double Percentage { get; private set; }

        private LanguageStats() { } // EF Core

        public LanguageStats(string name, long bytes)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Bytes = bytes;
        }

        public void CalculatePercentage(long totalBytes)
        {
            Percentage = totalBytes > 0
                ? Math.Round((Bytes / (double)totalBytes) * 100, 2)
                : 0;
        }
    }
}
