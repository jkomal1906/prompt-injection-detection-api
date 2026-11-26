using PromptInjectionDetection.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.BLL.Interfaces
{
    public interface IGeminiPromptAnalyzer
    {
        Task<GeminiAnalysisResult> AnalyzeAsync(
            string prompt,
            CancellationToken cancellationToken = default);
    }
}
