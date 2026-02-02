using GitHubAnalysis.DTOs;
//using GitHubAnalysis.DTOs.GitHubAnalysis.Application.DTOs;

namespace GitHubAnalysis.Services.IServices
{
    public interface IGitHubService
    {
        // -------------------- Repository --------------------

        Task<RepositoryDto> GetRepositoryAsync(string owner, string name);

        // -------------------- Languages --------------------

        Task<List<LanguageDto>> GetLanguagesAsync(string owner, string name);

        // -------------------- Contributors --------------------

        Task<List<ContributorDto>> GetContributorsAsync(
            string owner,
            string name,
            int count = 10);

        // -------------------- Metrics --------------------

        Task<RepositoryMetricsDto> GetMetricsAsync(string owner, string name);

        // -------------------- Health --------------------

        Task<RepositoryHealthDto> GetHealthAsync(string owner, string name);
    }
}
