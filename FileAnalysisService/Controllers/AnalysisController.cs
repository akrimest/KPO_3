using Microsoft.AspNetCore.Mvc;
using FileAnalysisService.Services;
using FileAnalysisService.Models;

namespace FileAnalysisService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly IAnalysisService _analysisService;
        private readonly IFileStoringServiceClient _fileStoringClient;
        private readonly ILogger<AnalysisController> _logger;

        public AnalysisController(
            IAnalysisService analysisService,
            IFileStoringServiceClient fileStoringClient,
            ILogger<AnalysisController> logger)
        {
            _analysisService = analysisService;
            _fileStoringClient = fileStoringClient;
            _logger = logger;
        }

        [HttpPost("analyze")]
        [ProducesResponseType(typeof(AnalysisReport), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<AnalysisReport>> AnalyzeSubmission([FromBody] AnalysisRequest request)
        {
            if (request.SubmissionId == 0 || request.FileId == 0 || request.AssignmentId == 0)
                return BadRequest(new { error = "Invalid request parameters" });

            try
            {
                var report = await _analysisService.AnalyzeSubmissionAsync(request.SubmissionId, request.FileId, request.AssignmentId);
                return Ok(new
                {
                    reportId = report.ReportId,
                    submissionId = report.SubmissionId,
                    plagiarismDetected = report.PlagiarismDetected,
                    plagiarismScore = report.PlagiarismScore,
                    matchedSubmissionIds = report.Matches.Select(m => m.MatchedSubmissionId).ToList(),
                    analysisTimestamp = report.AnalysisTimestamp
                });
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new { error = "File Storing Service unavailable" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing submission");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("report/{reportId}")]
        [ProducesResponseType(typeof(AnalysisReport), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AnalysisReport>> GetReport(int reportId)
        {
            try
            {
                var report = await _analysisService.GetReportAsync(reportId);
                return Ok(report);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }

        [HttpGet("submission/{submissionId}/report")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<object>> GetReportBySubmissionId(int submissionId)
        {
            try
            {
                var report = await _analysisService.GetReportBySubmissionIdAsync(submissionId);
                if (report == null)
                    return NotFound(new { error = $"Report not found for submissionId {submissionId}" });

                return Ok(new
                {
                    reportId = report.ReportId,
                    submissionId = report.SubmissionId,
                    plagiarismDetected = report.PlagiarismDetected,
                    plagiarismScore = report.PlagiarismScore,
                    matchedSubmissionIds = report.Matches.Select(m => m.MatchedSubmissionId).ToList(),
                    analysisTimestamp = report.AnalysisTimestamp
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting report for submission {submissionId}");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("assignment/{assignmentId}/reports")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public async Task<ActionResult<object>> GetAssignmentReports(int assignmentId)
        {
            try
            {
                var reports = await _analysisService.GetAssignmentReportsAsync(assignmentId);
                var submissions = await GetSubmissionsForReports(reports);

                return Ok(new
                {
                    assignmentId,
                    totalSubmissions = reports.Count,
                    plagiarismDetectedCount = reports.Count(r => r.PlagiarismDetected),
                    reports = reports.Select(r =>
                    {
                        var submission = submissions.FirstOrDefault(s => s.SubmissionId == r.SubmissionId);
                        return new
                        {
                            reportId = r.ReportId,
                            submissionId = r.SubmissionId,
                            studentName = submission?.StudentName ?? "Unknown",
                            plagiarismDetected = r.PlagiarismDetected,
                            plagiarismScore = r.PlagiarismScore,
                            submittedAt = submission?.SubmittedAt ?? r.AnalysisTimestamp,
                            analysisTimestamp = r.AnalysisTimestamp
                        };
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting assignment {assignmentId} reports");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        private async Task<List<SubmissionDto>> GetSubmissionsForReports(List<AnalysisReport> reports)
        {
            var submissions = new List<SubmissionDto>();
            foreach (var report in reports)
            {
                try
                {
                    var submission = await _fileStoringClient.GetSubmissionAsync(report.SubmissionId);
                    submissions.Add(submission);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to get submission {report.SubmissionId}");
                }
            }
            return submissions;
        }
    }

    public class AnalysisRequest
    {
        public int SubmissionId { get; set; }
        public int FileId { get; set; }
        public int AssignmentId { get; set; }
    }
}
