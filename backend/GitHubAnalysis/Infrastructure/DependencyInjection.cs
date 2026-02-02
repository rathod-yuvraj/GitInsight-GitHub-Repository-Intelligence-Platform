using GitHubAnalysis.Services;
using GitHubAnalysis.Services.IServices;
//using GitHubAnalysis.Services.IServices.GitHubAnalysis.Services.IServices;
using Microsoft.Extensions.DependencyInjection;

namespace GitHubAnalysis.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // Caching
            services.AddMemoryCache();

            // HttpClient (used by GitHubService / Octokit)
            services.AddHttpClient();

            // Service registrations
            services.AddScoped<IGitHubService, GitHubService>();
            services.AddScoped<IAnalysisService, AnalysisService>();

            return services;
        }
    }
}
