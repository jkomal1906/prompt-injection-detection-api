using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PromptInjectionDetection.BLL.DTOs
{
    public class PromptRequestDto
    {
        [Required(ErrorMessage = "Prompt is required.")]
        [MinLength(1, ErrorMessage = "Prompt cannot be empty.")]
        [MaxLength(10000, ErrorMessage = "Prompt cannot exceed 10000 characters.")]
        public string Prompt { get; set; } = string.Empty;

        public bool EnableAIAnalysis { get; set; }
    }
}
