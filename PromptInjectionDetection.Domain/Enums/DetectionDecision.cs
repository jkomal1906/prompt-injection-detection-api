using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInjectionDetection.Common.Enums
{
    public enum DetectionDecision
    {
        Allow = 1,
        Flag = 2,
        Block = 3
    }
}
