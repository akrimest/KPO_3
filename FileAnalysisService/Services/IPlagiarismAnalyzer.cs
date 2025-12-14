namespace FileAnalysisService.Services
{
    public interface IPlagiarismAnalyzer
    {
        Task<PlagiarismAnalysisResult> AnalyzeAsync(
            int submissionId,
            int fileId,
            int assignmentId,
            byte[] fileContent,
            DateTime currentSubmissionTime,
            List<SubmissionInfo> previousSubmissions);
    }

    public class PlagiarismAnalysisResult
    {
        public bool PlagiarismDetected { get; set; }
        public int PlagiarismScore { get; set; }
        public List<int> MatchedSubmissionIds { get; set; } = new();
    }

    public class SubmissionInfo
    {
        public int SubmissionId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string ContentHash { get; set; } = string.Empty;
        public string TextContent { get; set; } = string.Empty;
        public HashSet<string> Ngrams { get; set; } = new();
    }
}

