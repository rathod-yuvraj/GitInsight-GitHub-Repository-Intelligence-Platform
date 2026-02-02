namespace GitHubAnalysis.DTOs
{
    public class RepositoryMetricsDto
    {
        public int TotalContributors { get; set; }
        public int ActiveContributors { get; set; }
        public int TotalCommits { get; set; }
        public int TotalPullRequests { get; set; }
        public int TotalIssues { get; set; }
        public TimeSpan Age { get; set; }
        public double UpdatesPerMonth { get; set; }
    }

}
