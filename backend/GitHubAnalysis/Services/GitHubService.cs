using GitHubAnalysis.DTOs;
using GitHubAnalysis.Services.IServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Octokit;
using System.Net;

namespace GitHubAnalysis.Services
{
    public sealed class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly ILogger<GitHubService> _logger;

        public GitHubService(
            IConfiguration configuration,
            ILogger<GitHubService> logger)
        {
            _logger = logger;

            _client = new GitHubClient(
                new ProductHeaderValue("GitHubAnalysisTool"));

            var token = configuration["GitHub:Token"];
            if (!string.IsNullOrWhiteSpace(token))
            {
                _client.Credentials = new Credentials(token);
            }
            else
            {
                _logger.LogWarning(
                    "GitHub token not configured. Using unauthenticated client (rate limited).");
            }
        }

        // ==================================================
        // Repository
        // ==================================================
        public async Task<RepositoryDto> GetRepositoryAsync(string owner, string name)
        {
            ValidateRepositoryId(owner, name);

            try
            {
                var repo = await _client.Repository.Get(owner, name);
                return MapRepository(repo);
            }
            catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogWarning(
                    "Repository not found: {Owner}/{Repo}",
                    owner, name);

                throw new ApplicationException(
                    $"Repository {owner}/{name} not found");
            }
        }

        // ==================================================
        // Languages
        // ==================================================
        public async Task<List<LanguageDto>> GetLanguagesAsync(string owner, string name)
        {
            try
            {
                var languages = await _client.Repository
                    .GetAllLanguages(owner, name);

                var total = languages.Sum(l => l.NumberOfBytes);

                return languages.Select(l => new LanguageDto
                {
                    Name = l.Name,
                    Bytes = l.NumberOfBytes,
                    Percentage = total == 0
                        ? 0
                        : Math.Round((double)l.NumberOfBytes / total * 100, 2)
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to fetch languages for {Owner}/{Repo}",
                    owner, name);

                return new List<LanguageDto>();
            }
        }

        // ==================================================
        // Contributors
        // ==================================================
        public async Task<List<ContributorDto>> GetContributorsAsync(
            string owner,
            string name,
            int count = 10)
        {
            try
            {
                var contributors = await _client.Repository
                    .GetAllContributors(owner, name);

                return contributors
                    .Take(count)
                    .Select(c => new ContributorDto
                    {
                        Login = c.Login,
                        AvatarUrl = c.AvatarUrl,
                        ProfileUrl = c.HtmlUrl,
                        Contributions = c.Contributions,
                        Type = c.Type?.ToString() ?? "User"
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to fetch contributors for {Owner}/{Repo}",
                    owner, name);

                return new List<ContributorDto>();
            }
        }

        // ==================================================
        // Metrics
        // ==================================================
        public async Task<RepositoryMetricsDto> GetMetricsAsync(string owner, string name)
        {
            try
            {
                var repoTask = GetRepositoryAsync(owner, name);
                var commitsTask = GetCommitsAsync(owner, name);
                var prsTask = _client.Repository.PullRequest
                    .GetAllForRepository(owner, name);
				var issuesTask = _client.Issue
	 .GetAllForRepository(owner, name);

				var contributorsTask = GetContributorsAsync(owner, name, 100);

                await Task.WhenAll(
                    repoTask,
                    commitsTask,
                    prsTask,
                    issuesTask,
                    contributorsTask);

                var repo = await repoTask;
                var commits = await commitsTask;
                var contributors = await contributorsTask;

                var age = DateTime.UtcNow - repo.CreatedAt;
                var months = Math.Max(age.TotalDays / 30, 1);

                return new RepositoryMetricsDto
                {
                    TotalContributors = contributors.Count,
                    ActiveContributors = contributors.Count(c => c.Contributions > 0),
                    TotalCommits = commits.Count,
                    TotalPullRequests = (await prsTask).Count,
                    TotalIssues = (await issuesTask).Count,
                    Age = age,
                    UpdatesPerMonth = Math.Round(commits.Count / months, 2)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to calculate metrics for {Owner}/{Repo}",
                    owner, name);

                return new RepositoryMetricsDto();
            }
        }

        // ==================================================
        // Health
        // ==================================================
        public async Task<RepositoryHealthDto> GetHealthAsync(string owner, string name)
        {
            try
            {
                var repo = await GetRepositoryAsync(owner, name);
                var metrics = await GetMetricsAsync(owner, name);

                var (score, level) = CalculateHealth(repo, metrics);

                return new RepositoryHealthDto
                {
                    Score = score,
                    Level = level,
                    Status = GetStatus(repo),
                    LastActivity = repo.LastPushedAt ?? repo.UpdatedAt,
                    Strengths = GetStrengths(repo, metrics),
                    Concerns = GetConcerns(repo, metrics)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to calculate health for {Owner}/{Repo}",
                    owner, name);

                return new RepositoryHealthDto
                {
                    Score = 0,
                    Level = "Unknown",
                    Status = "Error"
                };
            }
        }

        // ==================================================
        // Helpers
        // ==================================================
        private static void ValidateRepositoryId(string owner, string name)
        {
            if (string.IsNullOrWhiteSpace(owner) ||
                string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Owner and repository name are required");
        }

        private static RepositoryDto MapRepository(Repository repo)
        {
            return new RepositoryDto
            {
                FullName = repo.FullName,
                Description = repo.Description,
                Url = repo.HtmlUrl,
                IsPrivate = repo.Private,
                IsArchived = repo.Archived,
                CreatedAt = repo.CreatedAt.UtcDateTime,
                UpdatedAt = repo.UpdatedAt.UtcDateTime,
                LastPushedAt = repo.PushedAt?.UtcDateTime,
                Stars = repo.StargazersCount,
                Forks = repo.ForksCount,
                Subscribers = repo.SubscribersCount,
                OpenIssues = repo.OpenIssuesCount,
                DefaultBranch = repo.DefaultBranch,
                License = repo.License?.Name,
                Homepage = repo.Homepage,
                Topics = repo.Topics?.ToList() ?? new List<string>()
            };
        }

        private async Task<IReadOnlyList<GitHubCommit>> GetCommitsAsync(
            string owner,
            string name)
        {
            return await _client.Repository.Commit
                .GetAll(owner, name, new CommitRequest());
        }

        private static (int score, string level) CalculateHealth(
            RepositoryDto repo,
            RepositoryMetricsDto metrics)
        {
            int score = 0;

            score += (DateTime.UtcNow - repo.UpdatedAt).Days switch
            {
                <= 7 => 40,
                <= 30 => 30,
                <= 90 => 20,
                <= 180 => 10,
                _ => 0
            };

            score += metrics.ActiveContributors switch
            {
                >= 10 => 30,
                >= 5 => 20,
                >= 2 => 15,
                >= 1 => 5,
                _ => 0
            };

            score += repo.Stars switch
            {
                >= 1000 => 20,
                >= 100 => 15,
                >= 10 => 10,
                > 0 => 5,
                _ => 0
            };

            if (!string.IsNullOrWhiteSpace(repo.License)) score += 5;
            if (!string.IsNullOrWhiteSpace(repo.Description)) score += 5;

            var level = score switch
            {
                >= 80 => "Excellent",
                >= 60 => "Good",
                >= 40 => "Fair",
                >= 20 => "Poor",
                _ => "Critical"
            };

            return (score, level);
        }

        private static string GetStatus(RepositoryDto repo)
        {
            if (repo.IsArchived) return "Archived";

            var days = (DateTime.UtcNow - repo.UpdatedAt).Days;
            return days <= 30 ? "Active"
                 : days <= 90 ? "Stale"
                 : "Inactive";
        }

        private static List<string> GetStrengths(
            RepositoryDto repo,
            RepositoryMetricsDto metrics)
        {
            var list = new List<string>();

            if ((DateTime.UtcNow - repo.UpdatedAt).Days <= 7)
                list.Add("Recently updated");

            if (metrics.ActiveContributors >= 3)
                list.Add($"Multiple active contributors ({metrics.ActiveContributors})");

            if (repo.Stars >= 100)
                list.Add($"Popular repository ({repo.Stars} stars)");

            if (!string.IsNullOrWhiteSpace(repo.License))
                list.Add($"Licensed ({repo.License})");

            if (!string.IsNullOrWhiteSpace(repo.Description))
                list.Add("Has clear description");

            return list;
        }

        private static List<string> GetConcerns(
            RepositoryDto repo,
            RepositoryMetricsDto metrics)
        {
            var list = new List<string>();

            if (repo.IsArchived)
                list.Add("Repository is archived");

            if ((DateTime.UtcNow - repo.UpdatedAt).Days > 90)
                list.Add("No recent updates");

            if (metrics.ActiveContributors <= 1)
                list.Add("Single contributor (bus factor risk)");

            if (repo.OpenIssues > 50)
                list.Add($"Large issue backlog ({repo.OpenIssues})");

            if (string.IsNullOrWhiteSpace(repo.License))
                list.Add("No license specified");

            return list;
        }
    }
}
