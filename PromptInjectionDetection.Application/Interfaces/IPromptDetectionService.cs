using PromptInjectionDetection.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.BLL.Interfaces
{
    public interface IPromptDetectionService
    {
        Task<PromptAnalysisResponseDto> AnalyzePromptAsync(
            PromptRequestDto request, CancellationToken cancellationToken);
    }
}
