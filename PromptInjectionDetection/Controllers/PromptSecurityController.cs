
using Microsoft.AspNetCore.Mvc;
using PromptInjectionDetection.BLL.DTOs;
using PromptInjectionDetection.BLL.Interfaces;

namespace PromptInjectionDetection.API.Controllers
{
    /// <summary>
    /// Provides endpoints for prompt security analysis.
    /// </summary>
    [ApiController]
    [Route("api/v1/prompt-security")]
    [Produces("application/json")]
    [Tags("Prompt Security")]
    public class PromptSecurityController : ControllerBase
    {
        private readonly IPromptDetectionService _service;

        public PromptSecurityController(
            IPromptDetectionService service)
        {
            _service = service;
        }

        /// <summary>
        /// Analyzes a prompt for potential prompt injection attacks.
        /// </summary>
        [HttpPost("analyze")]
        [EndpointSummary("Analyze a prompt for prompt injection")]
        [EndpointDescription(
            "Detects suspicious instructions and potential prompt injection attacks.")]
        public async Task<ActionResult<PromptAnalysisResponseDto>>
            AnalyzePrompt(
                [FromBody] PromptRequestDto request,
                CancellationToken cancellationToken)
        {
            var result = await _service.AnalyzePromptAsync(
                request,
                cancellationToken);

            return Ok(result);
        }
    }
}
