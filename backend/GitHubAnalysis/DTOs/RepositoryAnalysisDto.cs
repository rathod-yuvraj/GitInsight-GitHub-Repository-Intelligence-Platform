//using GitHubAnalysis.DTOs.GitHubAnalysis.Application.DTOs;

namespace GitHubAnalysis.DTOs
{
    public class RepositoryAnalysisDto
    {
        public RepositoryDto Repository { get; set; }
        public List<LanguageDto> Languages { get; set; } = new();
        public List<ContributorDto> TopContributors { get; set; } = new();
        public RepositoryMetricsDto Metrics { get; set; }
        public RepositoryHealthDto Health { get; set; }
        public DateTime AnalysisTimestamp { get; set; }
    }

}
