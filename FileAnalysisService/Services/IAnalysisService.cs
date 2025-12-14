using FileAnalysisService.Models;

namespace FileAnalysisService.Services
{
    public interface IAnalysisService
    {
        Task<AnalysisReport> AnalyzeSubmissionAsync(int submissionId, int fileId, int assignmentId);
        Task<AnalysisReport> GetReportAsync(int reportId);
        Task<AnalysisReport?> GetReportBySubmissionIdAsync(int submissionId);
        Task<List<AnalysisReport>> GetAssignmentReportsAsync(int assignmentId);
    }
}

