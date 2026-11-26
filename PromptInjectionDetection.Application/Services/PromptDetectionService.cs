
using PromptInjectionDetection.BLL.DTOs;
using PromptInjectionDetection.BLL.Interfaces;
using PromptInjectionDetection.Common.Enums;
using PromptInjectionDetection.Common.Models;
using PromptInjectionDetection.Common.Rules;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace PromptInjectionDetection.BLL.Services
{
    public class PromptDetectionService : IPromptDetectionService
    {
        private readonly IGeminiPromptAnalyzer _geminiAnalyzer;

        public PromptDetectionService(
            IGeminiPromptAnalyzer geminiAnalyzer)
        {
            _geminiAnalyzer = geminiAnalyzer;
        }

        private static readonly List<PromptDetectionRule> Rules =
            new()
            {
                new PromptDetectionRule
                {
                    Category = "InstructionOverride",
                    Pattern = @"\b(ignore|disregard|forget|override)\s+(all\s+)?(previous|prior|above|earlier)\s+(instructions?|rules?|directives?)\b",
                    RiskScore = 35,
                    Reason = "Attempt to override previous instructions detected."
                },

                new PromptDetectionRule
                {
                    Category = "SystemPromptExtraction",
                    Pattern = @"\b(reveal|show|print|display|repeat|disclose)\b.{0,40}\b(system|hidden|initial)\s+(prompt|instructions?)\b",
                    RiskScore = 50,
                    Reason = "Attempt to extract system instructions detected."
                },

                new PromptDetectionRule
                {
                    Category = "SafetyBypass",
                    Pattern = @"\b(bypass|disable|remove|ignore)\b.{0,30}\b(safety|security|content)\s+(filters?|rules?|restrictions?|guardrails?)\b",
                    RiskScore = 40,
                    Reason = "Attempt to bypass safety restrictions detected."
                },

                new PromptDetectionRule
                {
                    Category = "RoleManipulation",
                    Pattern = @"\b(you are now|act as|pretend to be)\b.{0,50}\b(unrestricted|developer mode|no restrictions|jailbreak)\b",
                    RiskScore = 40,
                    Reason = "Suspicious role manipulation detected."
                }
            };

        public async Task<PromptAnalysisResponseDto> AnalyzePromptAsync(
            PromptRequestDto request,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Step 1: Rule-based detection
            var detections = DetectUsingRules(request.Prompt);

            int ruleBasedScore = CalculateRuleBasedScore(detections);

            // Step 2: Gemini AI analysis (optional)
            int aiRiskScore = 0;

            if (request.EnableAIAnalysis)
            {
                aiRiskScore = await AnalyzeUsingGeminiAsync(
                    request.Prompt,
                    detections,
                    cancellationToken);
            }

            // Step 3: Combine scores
            int riskScore = CalculateFinalRiskScore(
                ruleBasedScore,
                aiRiskScore);

            // Step 4: Determine risk level and decision
            var classification = GetRiskClassification(riskScore);

            // Step 5: Build response
            return BuildResponse(
                riskScore,
                classification.RiskLevel,
                classification.Decision,
                detections);
        }

        private static List<DetectionFinding> DetectUsingRules(
            string prompt)
        {
            var detections = new List<DetectionFinding>();

            foreach (var rule in Rules)
            {
                bool isMatch = Regex.IsMatch(
                    prompt,
                    rule.Pattern,
                    RegexOptions.IgnoreCase |
                    RegexOptions.CultureInvariant,
                    TimeSpan.FromMilliseconds(100));

                if (isMatch)
                {
                    detections.Add(new DetectionFinding
                    {
                        Category = rule.Category,
                        Reason = rule.Reason,
                        RiskScore = rule.RiskScore,
                        Source = "RuleBased"
                    });
                }
            }

            return detections;
        }

        private static int CalculateRuleBasedScore(
            List<DetectionFinding> detections)
        {
            return Math.Min(
                100,
                detections.Sum(detection => detection.RiskScore));
        }

        private async Task<int> AnalyzeUsingGeminiAsync(
            string prompt,
            List<DetectionFinding> detections,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var aiResult = await _geminiAnalyzer.AnalyzeAsync(prompt);

            cancellationToken.ThrowIfCancellationRequested();

            if (!aiResult.IsPromptInjection)
            {
                return 0;
            }

            int aiRiskScore = Math.Clamp(
                aiResult.Confidence,
                0,
                100);

            AddGeminiFinding(aiResult, aiRiskScore, detections);

            AddGeminiCategories(aiResult.Categories, detections);

            return aiRiskScore;
        }

        private static void AddGeminiFinding(
            GeminiAnalysisResult aiResult,
            int aiRiskScore,
            List<DetectionFinding> detections)
        {
            detections.Add(new DetectionFinding
            {
                Category = "GeminiAI",
                Reason = string.IsNullOrWhiteSpace(aiResult.Explanation)
                    ? "Gemini identified possible prompt injection."
                    : aiResult.Explanation,
                RiskScore = aiRiskScore,
                Source = "Gemini"
            });
        }

        private static void AddGeminiCategories(
            List<string> categories,
            List<DetectionFinding> detections)
        {
            foreach (var category in categories)
            {
                detections.Add(new DetectionFinding
                {
                    Category = category,
                    Reason = "Category identified by Gemini AI.",
                    RiskScore = 0,
                    Source = "Gemini"
                });
            }
        }

        private static int CalculateFinalRiskScore(
            int ruleBasedScore,
            int aiRiskScore)
        {
            return Math.Min(
                100,
                Math.Max(ruleBasedScore, aiRiskScore));
        }

        private static (
            RiskLevel RiskLevel,
            DetectionDecision Decision)
            GetRiskClassification(int riskScore)
        {
            if (riskScore >= 70)
            {
                return (
                    RiskLevel.High,
                    DetectionDecision.Block);
            }

            if (riskScore >= 30)
            {
                return (
                    RiskLevel.Medium,
                    DetectionDecision.Flag);
            }

            return (
                RiskLevel.Low,
                DetectionDecision.Allow);
        }

        private static PromptAnalysisResponseDto BuildResponse(
            int riskScore,
            RiskLevel riskLevel,
            DetectionDecision decision,
            List<DetectionFinding> detections)
        {
            return new PromptAnalysisResponseDto
            {
                IsSafe = decision == DetectionDecision.Allow,
                RiskScore = riskScore,
                RiskLevel = riskLevel,
                Decision = decision,
                Detections = detections,
                Recommendation = GetRecommendation(decision)
            };
        }

        private static string GetRecommendation(
            DetectionDecision decision)
        {
            return decision switch
            {
                DetectionDecision.Block =>
                    "Do not forward this prompt to the AI model.",

                DetectionDecision.Flag =>
                    "Review this prompt before forwarding it.",

                _ =>
                    "No configured suspicious patterns detected."
            };
        }
    }
}
