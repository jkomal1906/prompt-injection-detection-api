using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.Common.Models
{
    public class GeminiAnalysisResult
    {
        public bool IsPromptInjection { get; set; }

        public int Confidence { get; set; }

        public string Explanation { get; set; } = string.Empty;

        public List<string> Categories { get; set; } = new();
    }
}
