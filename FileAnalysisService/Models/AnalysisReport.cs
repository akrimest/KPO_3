namespace FileAnalysisService.Models
{
    public class AnalysisReport
    {
        public int ReportId { get; set; }
        public int SubmissionId { get; set; }
        public int FileId { get; set; }
        public int AssignmentId { get; set; }
        public int PlagiarismScore { get; set; }
        public bool PlagiarismDetected { get; set; }
        public string Status { get; set; } = "pending";
        public string ErrorMessage { get; set; } = string.Empty;
        public DateTime AnalysisTimestamp { get; set; } = DateTime.UtcNow;

        public ICollection<PlagiarismMatch> Matches { get; set; } = new List<PlagiarismMatch>();
    }
}

