using Microsoft.AspNetCore.Http;

namespace ApiGateway.Services
{
    public interface IGatewayService
    {
        Task<SubmissionAnalysisDto> SubmitWorkAsync(IFormFile file, string studentName, int assignmentId);

        Task<AnalysisReportDto> GetSubmissionReportAsync(int submissionId);

        Task<AssignmentAnalyticsDto> GetAssignmentAnalyticsAsync(int assignmentId);
    }

    public class SubmissionAnalysisDto
    {
        public int SubmissionId { get; set; }
        public int FileId { get; set; }
        public string Status { get; set; } = string.Empty;
        public bool PlagiarismDetected { get; set; }
        public int PlagiarismScore { get; set; }
    }

    public class AnalysisReportDto
    {
        public int ReportId { get; set; }
        public int SubmissionId { get; set; }
        public bool PlagiarismDetected { get; set; }
        public int PlagiarismScore { get; set; }
        public List<int> MatchedSubmissionIds { get; set; } = new();
        public DateTime AnalysisTimestamp { get; set; }
    }

    public class AssignmentAnalyticsDto
    {
        public int AssignmentId { get; set; }
        public int TotalSubmissions { get; set; }
        public int PlagiarismDetectedCount { get; set; }

        public List<AssignmentSubmissionReportDto> Reports { get; set; } = new();
    }

    public class AssignmentSubmissionReportDto
    {
        public int ReportId { get; set; }
        public int SubmissionId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public bool PlagiarismDetected { get; set; }
        public int PlagiarismScore { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime AnalysisTimestamp { get; set; }
    }
}
