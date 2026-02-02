namespace GitHubAnalysis.DTOs
{
    public class RepositoryHealthDto
    {
        public int Score { get; set; }
        public string Level { get; set; }
        public string Status { get; set; }
        public DateTime LastActivity { get; set; }
        public List<string> Strengths { get; set; } = new();
        public List<string> Concerns { get; set; } = new();
    }

}
