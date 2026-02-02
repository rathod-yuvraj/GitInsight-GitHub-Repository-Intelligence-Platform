namespace GitHubAnalysis.Models.enums
{
    // Domain/Enums/RepositoryHealth.cs
   

    public enum RepositoryHealth
    {
        Unknown = 0,
        Excellent = 1,
        Good = 2,
        Fair = 3,
        Poor = 4,
        Stale = 5
    }

    // Domain/Enums/ActivityLevel.cs
    public enum ActivityLevel
    {
        Unknown = 0,
        VeryHigh = 1,
        High = 2,
        Medium = 3,
        Low = 4,
        Inactive = 5
    }
}
