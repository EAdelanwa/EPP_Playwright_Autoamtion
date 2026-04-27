using System;

namespace AutomationRegression.Support
{
    public class TestRunModel
    {
        public string RunId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string ReportPath { get; set; } = string.Empty;
        public int TotalTests { get; set; }
        public int PassedTests { get; set; }
        public int FailedTests { get; set; }
        public int SkippedTests { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
