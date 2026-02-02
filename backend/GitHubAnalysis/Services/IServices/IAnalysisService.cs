using GitHubAnalysis.DTOs;

namespace GitHubAnalysis.Services.IServices
{
    /// <summary>
    /// Provides repository analysis and reporting services for GitHub repositories.
    /// </summary>
    public interface IAnalysisService
    {
        /// <summary>
        /// Analyzes a GitHub repository using a full GitHub repository URL.
        /// Example: https://github.com/owner/repository
        /// </summary>
        /// <param name="repositoryUrl">Full GitHub repository URL.</param>
        /// <returns>Comprehensive repository analysis result.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when the repository URL is invalid or cannot be parsed.
        /// </exception>
        Task<RepositoryAnalysisDto> AnalyzeRepositoryAsync(string repositoryUrl);

        /// <summary>
        /// Analyzes a GitHub repository using owner and repository name.
        /// </summary>
        /// <param name="owner">GitHub repository owner.</param>
        /// <param name="name">GitHub repository name.</param>
        /// <returns>Comprehensive repository analysis result.</returns>
        /// <exception cref="ArgumentException">
        /// Thrown when owner or repository name is invalid.
        /// </exception>
        /// <exception cref="ApplicationException">
        /// Thrown when the repository does not exist.
        /// </exception>
        Task<RepositoryAnalysisDto> AnalyzeRepositoryAsync(string owner, string name);

        /// <summary>
        /// Generates a Markdown-formatted report from a repository analysis result.
        /// </summary>
        /// <param name="analysis">Repository analysis data.</param>
        /// <returns>Markdown report as a string.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the analysis object is null.
        /// </exception>
        Task<string> GenerateMarkdownReportAsync(RepositoryAnalysisDto analysis);
    }
}
