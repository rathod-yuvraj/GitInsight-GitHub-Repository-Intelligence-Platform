namespace GitHubAnalysis.DTOs
{
    public class ContributorDto
    {
        public string Login { get; set; }
        public string AvatarUrl { get; set; }
        public string ProfileUrl { get; set; }
        public int Contributions { get; set; }
        public string Type { get; set; }
    }

}
