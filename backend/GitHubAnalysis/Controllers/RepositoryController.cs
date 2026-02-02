using Microsoft.AspNetCore.Mvc;
using GitHubAnalysis.Services.IServices;
using GitHubAnalysis.DTOs;

namespace GitHubAnalysis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class RepositoryController : ControllerBase
    {
        private readonly IAnalysisService _analysisService;
        private readonly ILogger<RepositoryController> _logger;

        public RepositoryController(
            IAnalysisService analysisService,
            ILogger<RepositoryController> logger)
        {
            _analysisService = analysisService;
            _logger = logger;
        }

        // ============================================
        // Analyze via full repository URL
        // ============================================
        /// <summary>
        /// Analyze a GitHub repository using full repository URL
        /// </summary>
        [HttpPost("analyze")]
        [ProducesResponseType(typeof(RepositoryAnalysisDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AnalyzeRepository(
            [FromBody] AnalyzeRepositoryRequest request)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid analyze request payload");
                return BadRequest(ModelState);
            }

            try
            {
                _logger.LogInformation(
                    "Starting analysis for repository URL: {RepositoryUrl}",
                    request.RepositoryUrl);

                var result = await _analysisService
                    .AnalyzeRepositoryAsync(request.RepositoryUrl);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid repository URL");
                return BadRequest(new { error = ex.Message });
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not found"))
            {
                _logger.LogWarning(ex, "Repository not found");
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during repository analysis");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { error = "An unexpected error occurred while analyzing the repository" });
            }
        }

        // ============================================
        // Analyze via owner/repo
        // ============================================
        /// <summary>
        /// Analyze a GitHub repository using owner and repository name
        /// </summary>
        [HttpGet("analyze/{owner}/{name}")]
        [ProducesResponseType(typeof(RepositoryAnalysisDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ResponseCache(Duration = 300)]
        public async Task<IActionResult> AnalyzeRepositoryByName(
            [FromRoute] string owner,
            [FromRoute] string name)
        {
            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { error = "Owner and repository name are required" });
            }

            try
            {
                _logger.LogInformation(
                    "Starting analysis for repository {Owner}/{Repo}",
                    owner, name);

                var result = await _analysisService
                    .AnalyzeRepositoryAsync(owner, name);

                return Ok(result);
            }
            catch (ApplicationException ex) when (ex.Message.Contains("not found"))
            {
                _logger.LogWarning(ex, "Repository not found: {Owner}/{Repo}", owner, name);
                return NotFound(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error during analysis for {Owner}/{Repo}",
                    owner, name);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { error = "An unexpected error occurred while analyzing the repository" });
            }
        }

        // ============================================
        // Markdown Report
        // ============================================
        /// <summary>
        /// Get repository analysis report in Markdown format
        /// </summary>
        [HttpGet("analyze/{owner}/{name}/report")]
        [Produces("text/markdown")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAnalysisReport(
            [FromRoute] string owner,
            [FromRoute] string name)
        {
            if (string.IsNullOrWhiteSpace(owner) || string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { error = "Owner and repository name are required" });
            }

            try
            {
                _logger.LogInformation(
                    "Generating markdown report for {Owner}/{Repo}",
                    owner, name);

                var analysis = await _analysisService
                    .AnalyzeRepositoryAsync(owner, name);

                var report = await _analysisService
                    .GenerateMarkdownReportAsync(analysis);

                return Content(report, "text/markdown");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to generate markdown report for {Owner}/{Repo}",
                    owner, name);

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new { error = "Failed to generate analysis report" });
            }
        }

        // ============================================
        // Health Check
        // ============================================
        /// <summary>
        /// API health check endpoint
        /// </summary>
        [HttpGet("health")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult HealthCheck()
        {
            return Ok(new
            {
                status = "Healthy",
                service = "GitHubAnalysis API",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
