namespace GitHubAnalysis.DTOs
{
    public class RepositoryDto
    {
        // Identity
        public string FullName { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;

        // Metadata
        public string? Description { get; set; }
        public string? Homepage { get; set; }
        public string? License { get; set; }
        public string DefaultBranch { get; set; } = "main";

        // Status
        public bool IsPrivate { get; set; }
        public bool IsArchived { get; set; }

        // Dates
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastPushedAt { get; set; }

        // Statistics
        public int Stars { get; set; }
        public int Forks { get; set; }

        /// <summary>
        /// Number of subscribers (not stargazers).
        /// Replaces obsolete SubscribersCount.
        /// </summary>
        public int Subscribers { get; set; }

        public int OpenIssues { get; set; }

        // Topics / Tags
        public List<string> Topics { get; set; } = new();
    }
}
