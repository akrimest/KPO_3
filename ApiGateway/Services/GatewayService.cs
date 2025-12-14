using Microsoft.AspNetCore.Http;

namespace ApiGateway.Services
{
    public class GatewayService : IGatewayService
    {
        private readonly IFileStoringServiceClient _fileStoringClient;
        private readonly IFileAnalysisServiceClient _analysisClient;
        private readonly ILogger<GatewayService> _logger;

        public GatewayService(
            IFileStoringServiceClient fileStoringClient,
            IFileAnalysisServiceClient analysisClient,
            ILogger<GatewayService> logger)
        {
            _fileStoringClient = fileStoringClient;
            _analysisClient = analysisClient;
            _logger = logger;
        }

        public async Task<SubmissionAnalysisDto> SubmitWorkAsync(IFormFile file, string studentName, int assignmentId)
        {
            _logger.LogInformation("Submitting work. Student: {Student}, Assignment: {AssignmentId}", studentName, assignmentId);

            FileMetadataDto? fileMetadata = null;
            SubmissionDto? submission = null;

            try
            {
                _logger.LogInformation("Step 1: Uploading file to FileStoringService");
                fileMetadata = await _fileStoringClient.UploadFileAsync(file);

                if (fileMetadata == null || fileMetadata.FileId <= 0)
                    throw new InvalidOperationException("FileStoringService вернул некорректный FileId.");

                _logger.LogInformation("File uploaded. FileId = {FileId}", fileMetadata.FileId);

                _logger.LogInformation("Step 2: Checking uploaded file metadata");
                var fileCheck = await _fileStoringClient.GetFileMetadataAsync(fileMetadata.FileId);

                if (fileCheck == null || fileCheck.FileId != fileMetadata.FileId)
                    throw new InvalidOperationException($"Не удалось получить метаданные для FileId={fileMetadata.FileId}.");

                _logger.LogInformation("File metadata OK. FileName = {FileName}", fileCheck.FileName);

                _logger.LogInformation("Step 3: Creating submission");
                submission = await _fileStoringClient.CreateSubmissionAsync(studentName, assignmentId, fileMetadata.FileId);

                if (submission == null || submission.SubmissionId <= 0)
                    throw new InvalidOperationException("FileStoringService вернул некорректный SubmissionId.");

                _logger.LogInformation("Submission created. SubmissionId = {SubmissionId}", submission.SubmissionId);

                _logger.LogInformation("Step 4: Calling FileAnalysisService");
                var report = await _analysisClient.AnalyzeAsync(submission.SubmissionId, fileMetadata.FileId, assignmentId);

                if (report == null)
                    throw new InvalidOperationException("FileAnalysisService вернул пустой отчет.");

                _logger.LogInformation("Analysis result. Detected={Detected}, Score={Score}", report.PlagiarismDetected, report.PlagiarismScore);

                _logger.LogInformation("Step 5: Checking stored report");
                var reportCheck = await _analysisClient.GetReportBySubmissionIdAsync(submission.SubmissionId);

                if (reportCheck == null)
                {
                    _logger.LogWarning("Report for SubmissionId={SubmissionId} not found on re-check.", submission.SubmissionId);
                }
                else
                {
                    _logger.LogInformation("Stored report OK. ReportId={ReportId}", reportCheck.ReportId);
                }

                return new SubmissionAnalysisDto
                {
                    SubmissionId = submission.SubmissionId,
                    FileId = fileMetadata.FileId,
                    Status = "analyzed",
                    PlagiarismDetected = report.PlagiarismDetected,
                    PlagiarismScore = report.PlagiarismScore
                };
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error while calling inner services");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during SubmitWorkAsync, rollback not implemented");
                throw;
            }
        }

        public async Task<AnalysisReportDto> GetSubmissionReportAsync(int submissionId)
        {
            _logger.LogInformation("GetSubmissionReportAsync for SubmissionId={SubmissionId}", submissionId);

            try
            {
                var report = await _analysisClient.GetReportBySubmissionIdAsync(submissionId);

                return new AnalysisReportDto
                {
                    ReportId = report.ReportId,
                    SubmissionId = report.SubmissionId,
                    PlagiarismDetected = report.PlagiarismDetected,
                    PlagiarismScore = report.PlagiarismScore,
                    MatchedSubmissionIds = report.MatchedSubmissionIds.ToList(),
                    AnalysisTimestamp = report.AnalysisTimestamp
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting submission report");
                throw;
            }
        }

        public async Task<AssignmentAnalyticsDto> GetAssignmentAnalyticsAsync(int assignmentId)
        {
            _logger.LogInformation("GetAssignmentAnalyticsAsync for AssignmentId={AssignmentId}", assignmentId);

            try
            {
                return await _analysisClient.GetAssignmentReportsAsync(assignmentId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while getting assignment analytics");
                throw;
            }
        }
    }
}
