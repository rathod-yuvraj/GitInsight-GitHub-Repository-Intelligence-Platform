using System.ComponentModel.DataAnnotations;

namespace GitHubAnalysis.DTOs
{
    public class AnalyzeRepositoryRequest
    {
        [Required]
        [Url]
        public string RepositoryUrl { get; set; }

        public bool IncludeLanguages { get; set; } = true;
        public bool IncludeContributors { get; set; } = true;
        public bool IncludeMetrics { get; set; } = true;
        public int ContributorCount { get; set; } = 10;
    }

}
