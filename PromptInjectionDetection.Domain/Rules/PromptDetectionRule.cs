using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.Common.Rules
{
    public class PromptDetectionRule
    {
        public string Category { get; set; } = string.Empty;

        public string Pattern { get; set; } = string.Empty;

        public int RiskScore { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}
