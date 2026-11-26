using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.Common.Models
{
    public class DetectionFinding
    {
        public string Category { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public int RiskScore { get; set; }

        public string Source { get; set; } = "RuleBased";
    }

}
