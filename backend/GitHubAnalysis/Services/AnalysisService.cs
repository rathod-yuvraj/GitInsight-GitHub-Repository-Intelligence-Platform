using GitHubAnalysis.DTOs;
using GitHubAnalysis.Services.IServices;
using Microsoft.Extensions.Logging;
using System.Text;

namespace GitHubAnalysis.Services
{
    public class AnalysisService : IAnalysisService
    {
        private readonly IGitHubService _gitHubService;
        private readonly ILogger<AnalysisService> _logger;

        public AnalysisService(
            IGitHubService gitHubService,
            ILogger<AnalysisService> logger)
        {
            _gitHubService = gitHubService;
            _logger = logger;
        }

        // ==================================================
        // Public API
        // ==================================================
        public async Task<RepositoryAnalysisDto> AnalyzeRepositoryAsync(string repositoryUrl)
        {
            if (string.IsNullOrWhiteSpace(repositoryUrl))
                throw new ArgumentException("Repository URL cannot be empty", nameof(repositoryUrl));

            var (owner, name) = ParseRepositoryIdentifier(repositoryUrl);
            return await AnalyzeRepositoryAsync(owner, name);
        }

        public async Task<RepositoryAnalysisDto> AnalyzeRepositoryAsync(string owner, string name)
        {
            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Owner and repository name are required");

            _logger.LogInformation(
                "Starting repository analysis for {Owner}/{Repo}",
                owner, name);

            try
            {
                var repositoryTask = _gitHubService.GetRepositoryAsync(owner, name);
                var languagesTask = _gitHubService.GetLanguagesAsync(owner, name);
                var contributorsTask = _gitHubService.GetContributorsAsync(owner, name);
                var metricsTask = _gitHubService.GetMetricsAsync(owner, name);
                var healthTask = _gitHubService.GetHealthAsync(owner, name);

                await Task.WhenAll(
                    repositoryTask,
                    languagesTask,
                    contributorsTask,
                    metricsTask,
                    healthTask);

                return new RepositoryAnalysisDto
                {
                    Repository = repositoryTask.Result,
                    Languages = languagesTask.Result,
                    TopContributors = contributorsTask.Result,
                    Metrics = metricsTask.Result,
                    Health = healthTask.Result,
                    AnalysisTimestamp = DateTime.UtcNow
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Repository analysis failed for {Owner}/{Repo}",
                    owner, name);

                throw;
            }
        }

        // ==================================================
        // Markdown Report
        // ==================================================
        public Task<string> GenerateMarkdownReportAsync(RepositoryAnalysisDto analysis)
        {
            if (analysis == null)
                throw new ArgumentNullException(nameof(analysis));

            var sb = new StringBuilder();

            sb.AppendLine("# GitHub Repository Analysis");
            sb.AppendLine($"## {analysis.Repository?.FullName ?? "Unknown Repository"}");
            sb.AppendLine();
            sb.AppendLine($"**Analysis Date:** {analysis.AnalysisTimestamp:yyyy-MM-dd HH:mm:ss} UTC");
            sb.AppendLine();

            AppendOverview(sb, analysis);
            AppendHealth(sb, analysis);
            AppendLanguages(sb, analysis);
            AppendContributors(sb, analysis);
            AppendMetrics(sb, analysis);

            return Task.FromResult(sb.ToString());
        }

        // ==================================================
        // Markdown Sections
        // ==================================================
        private static void AppendOverview(StringBuilder sb, RepositoryAnalysisDto analysis)
        {
            var repo = analysis.Repository;

            sb.AppendLine("## 📦 Repository Overview");
            sb.AppendLine($"- **Description:** {repo.Description ?? "N/A"}");
            sb.AppendLine($"- **URL:** {repo.Url}");
            sb.AppendLine($"- **Created On:** {repo.CreatedAt:yyyy-MM-dd}");
            sb.AppendLine($"- **Last Updated:** {repo.UpdatedAt:yyyy-MM-dd}");
            sb.AppendLine($"- **Stars:** ⭐ {repo.Stars}");
            sb.AppendLine($"- **Forks:** 🍴 {repo.Forks}");
            sb.AppendLine($"- **Open Issues:** 🐞 {repo.OpenIssues}");
            sb.AppendLine($"- **License:** {repo.License ?? "Not specified"}");
            sb.AppendLine($"- **Status:** {analysis.Health.Status}");
            sb.AppendLine();
        }

        private static void AppendHealth(StringBuilder sb, RepositoryAnalysisDto analysis)
        {
            sb.AppendLine("## 🏥 Repository Health");
            sb.AppendLine($"**Score:** {analysis.Health.Score}/100");
            sb.AppendLine($"**Level:** {analysis.Health.Level}");
            sb.AppendLine();

            sb.AppendLine("### ✅ Strengths");
            foreach (var strength in analysis.Health.Strengths)
                sb.AppendLine($"- {strength}");

            if (analysis.Health.Concerns.Any())
            {
                sb.AppendLine();
                sb.AppendLine("### ⚠️ Concerns");
                foreach (var concern in analysis.Health.Concerns)
                    sb.AppendLine($"- {concern}");
            }

            sb.AppendLine();
        }

        private static void AppendLanguages(StringBuilder sb, RepositoryAnalysisDto analysis)
        {
            sb.AppendLine("## 💻 Language Breakdown");

            foreach (var language in analysis.Languages
                         .OrderByDescending(l => l.Percentage))
            {
                sb.AppendLine(
                    $"- **{language.Name}**: {language.Percentage}% ({FormatBytes(language.Bytes)})");
            }

            sb.AppendLine();
        }

        private static void AppendContributors(StringBuilder sb, RepositoryAnalysisDto analysis)
        {
            sb.AppendLine(
                $"## 👥 Contributors ({analysis.Metrics.TotalContributors} total, {analysis.Metrics.ActiveContributors} active)");

            foreach (var contributor in analysis.TopContributors.Take(5))
            {
                sb.AppendLine(
                    $"- **[{contributor.Login}]({contributor.ProfileUrl})** — {contributor.Contributions} contributions");
            }

            sb.AppendLine();
        }

        private static void AppendMetrics(StringBuilder sb, RepositoryAnalysisDto analysis)
        {
            sb.AppendLine("## 📈 Repository Metrics");
            sb.AppendLine($"- **Repository Age:** {Math.Round(analysis.Metrics.Age.TotalDays)} days");
            sb.AppendLine($"- **Total Commits:** {analysis.Metrics.TotalCommits}");
            sb.AppendLine($"- **Total Pull Requests:** {analysis.Metrics.TotalPullRequests}");
            sb.AppendLine($"- **Updates per Month:** {analysis.Metrics.UpdatesPerMonth}");
        }

        // ==================================================
        // Helpers
        // ==================================================
        private static (string owner, string name) ParseRepositoryIdentifier(string input)
        {
            if (Uri.TryCreate(input, UriKind.Absolute, out var uri))
            {
                if (!uri.Host.Equals("github.com", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Only github.com URLs are supported");

                var segments = uri.AbsolutePath
                    .Split('/', StringSplitOptions.RemoveEmptyEntries);

                if (segments.Length < 2)
                    throw new ArgumentException("Invalid GitHub repository URL");

                return (segments[0], segments[1]);
            }

            var parts = input.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2)
                return (parts[0], parts[1]);

            throw new ArgumentException(
                "Invalid repository identifier. Use owner/name or a full GitHub URL");
        }

        private static string FormatBytes(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int index = 0;

            while (size >= 1024 && index < units.Length - 1)
            {
                size /= 1024;
                index++;
            }

            return $"{size:0.##} {units[index]}";
        }
    }
}
