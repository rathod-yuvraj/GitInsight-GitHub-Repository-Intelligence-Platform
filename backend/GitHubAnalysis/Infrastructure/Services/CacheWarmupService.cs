namespace GitHubAnalysis.Infrastructure.Services;
using global::GitHubAnalysis.Services.IServices;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


    public class CacheWarmupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IMemoryCache _cache;
        private readonly ILogger<CacheWarmupService> _logger;

        public CacheWarmupService(
            IServiceProvider serviceProvider,
            IMemoryCache cache,
            ILogger<CacheWarmupService> logger)
        {
            _serviceProvider = serviceProvider;
            _cache = cache;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Cache warmup service started.");

            // Delay to ensure app startup is complete
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

            try
            {
                using var scope = _serviceProvider.CreateScope();
                var gitHubService = scope.ServiceProvider.GetRequiredService<IGitHubService>();

                // 🔁 Popular / demo repositories
                var repositories = new List<(string owner, string repo)>
                {
                    ("dotnet", "runtime"),
                    ("microsoft", "aspnetcore"),
                    ("facebook", "react"),
                    ("angular", "angular")
                };

                foreach (var (owner, repo) in repositories)
                {
                    if (stoppingToken.IsCancellationRequested)
                        break;

                    var cacheKey = $"repo_health_{owner}_{repo}";

                    if (!_cache.TryGetValue(cacheKey, out _))
                    {
                        _logger.LogInformation("Warming cache for {Owner}/{Repo}", owner, repo);

                        var health = await gitHubService.GetHealthAsync(owner, repo);

                        _cache.Set(
                            cacheKey,
                            health,
                            TimeSpan.FromMinutes(30));
                    }
                }

                _logger.LogInformation("Cache warmup completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cache warmup failed.");
            }
        }
    
}
