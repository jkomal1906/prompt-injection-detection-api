using PromptInjectionDetection.Common.Enums;
using PromptInjectionDetection.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.BLL.DTOs
{
    public class PromptAnalysisResponseDto
    {
        public bool IsSafe { get; set; }

        public int RiskScore { get; set; }

        public RiskLevel RiskLevel { get; set; }

        public DetectionDecision Decision { get; set; }

        public List<DetectionFinding> Detections { get; set; } = new();

        public string Recommendation { get; set; } = string.Empty;
    }
}
