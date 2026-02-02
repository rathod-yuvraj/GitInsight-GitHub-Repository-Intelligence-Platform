using Octokit;

namespace GitHubAnalysis.Models
{
    /// <summary>
    /// Domain entity representing a GitHub repository.
    /// </summary>
    public class Repository
    {
        // EF Core
        public int Id { get; private set; }

        // Identity
        public string Owner { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string FullName => $"{Owner}/{Name}";
        public string Url { get; private set; } = string.Empty;

        // Metadata
        public string? Description { get; private set; }
        public string? Homepage { get; private set; }
        public string? License { get; private set; }
        public string DefaultBranch { get; private set; } = "main";

        // Status
        public bool IsPrivate { get; private set; }
        public bool IsArchived { get; private set; }
        public bool IsTemplate { get; private set; }

        // Dates
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }
        public DateTime? PushedAt { get; private set; }

        // Statistics
        public int Stars { get; private set; }
        public int Subscribers { get; private set; } // replaces Subscribers
        public int Forks { get; private set; }
        public int OpenIssues { get; private set; }

        // Collections
        public string[] Topics { get; private set; } = Array.Empty<string>();
        public LanguageStats[] Languages { get; private set; } = Array.Empty<LanguageStats>();

        // Navigation
        public List<Contributor> Contributors { get; private set; } = new();

        // Required by EF Core
        private Repository() { }

        // Factory constructor
        public Repository(
            string owner,
            string name,
            string? description,
            int stars,
            int forks,
            int subscribers,
            DateTime createdAt,
            DateTime updatedAt)
        {
            Owner = owner ?? throw new ArgumentNullException(nameof(owner));
            Name = name ?? throw new ArgumentNullException(nameof(name));

            Description = description;
            Stars = stars;
            Forks = forks;
            Subscribers = subscribers;

            CreatedAt = createdAt;
            UpdatedAt = updatedAt;

            Url = $"https://github.com/{owner}/{name}";
        }

        // Domain behavior
        public void UpdateMetrics(
            int stars,
            int forks,
            int subscribers,
            int openIssues,
            DateTime updatedAt,
            DateTime? pushedAt = null)
        {
            Stars = stars;
            Forks = forks;
            Subscribers = subscribers;
            OpenIssues = openIssues;
            UpdatedAt = updatedAt;
            PushedAt = pushedAt;
        }

        public void UpdateMetadata(
            string? description,
            string? homepage,
            string? license,
            string defaultBranch,
            bool isPrivate,
            bool isArchived,
            bool isTemplate)
        {
            Description = description;
            Homepage = homepage;
            License = license;
            DefaultBranch = defaultBranch;

            IsPrivate = isPrivate;
            IsArchived = isArchived;
            IsTemplate = isTemplate;
        }

        public void SetTopics(IEnumerable<string> topics)
        {
            Topics = topics?.ToArray() ?? Array.Empty<string>();
        }

        public void SetLanguages(IEnumerable<LanguageStats> languages)
        {
            Languages = languages?.ToArray() ?? Array.Empty<LanguageStats>();
        }
    }
}
