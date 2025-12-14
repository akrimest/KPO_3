namespace ApiGateway.Services
{
    public interface IFileAnalysisServiceClient
    {
        Task<AnalysisReportResponseDto> AnalyzeAsync(int submissionId, int fileId, int assignmentId);

        Task<AnalysisReportResponseDto> GetReportBySubmissionIdAsync(int submissionId);

        Task<AssignmentAnalyticsDto> GetAssignmentReportsAsync(int assignmentId);
    }

    public class AnalysisReportResponseDto
    {
        public int ReportId { get; set; }
        public int SubmissionId { get; set; }
        public int FileId { get; set; }
        public int AssignmentId { get; set; }
        public int PlagiarismScore { get; set; }
        public bool PlagiarismDetected { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public DateTime AnalysisTimestamp { get; set; }
        public List<int> MatchedSubmissionIds { get; set; } = new();
    }
}
