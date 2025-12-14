using FileAnalysisService.Data;
using FileAnalysisService.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace FileAnalysisService.Services
{
    public class AnalysisService : IAnalysisService
    {
        private readonly AnalysisContext _context;
        private readonly IFileStoringServiceClient _fileStoringClient;
        private readonly IPlagiarismAnalyzer _plagiarismAnalyzer;
        private readonly ILogger<AnalysisService> _logger;

        public AnalysisService(
            AnalysisContext context,
            IFileStoringServiceClient fileStoringClient,
            IPlagiarismAnalyzer plagiarismAnalyzer,
            ILogger<AnalysisService> logger)
        {
            _context = context;
            _fileStoringClient = fileStoringClient;
            _plagiarismAnalyzer = plagiarismAnalyzer;
            _logger = logger;
        }

        public async Task<AnalysisReport> AnalyzeSubmissionAsync(int submissionId, int fileId, int assignmentId)
        {
            _logger.LogInformation($"Начало анализа подачи {submissionId}");

            var report = new AnalysisReport
            {
                SubmissionId = submissionId,
                FileId = fileId,
                AssignmentId = assignmentId,
                Status = "pending",
                AnalysisTimestamp = DateTime.UtcNow
            };

            try
            {
                var fileContent = await _fileStoringClient.GetFileContentAsync(fileId);
                var allSubmissions = await _fileStoringClient.GetAssignmentSubmissionsAsync(assignmentId);

                var currentSubmission = allSubmissions.FirstOrDefault(s => s.SubmissionId == submissionId);
                var currentSubmissionTime = currentSubmission?.SubmittedAt ?? DateTime.UtcNow;

                var submissionInfos = new List<SubmissionInfo>();
                foreach (var submission in allSubmissions)
                {
                    try
                    {
                        var submissionFile = await _fileStoringClient.GetFileContentAsync(submission.FileId);
                        var text = ExtractText(submissionFile.Content);
                        var ngrams = ComputeNgrams(text);
                        
                        submissionInfos.Add(new SubmissionInfo
                        {
                            SubmissionId = submission.SubmissionId,
                            StudentName = submission.StudentName,
                            SubmittedAt = submission.SubmittedAt,
                            ContentHash = ComputeHash(submissionFile.Content),
                            TextContent = text,
                            Ngrams = ngrams
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning($"Не удалось получить информацию о подаче {submission.SubmissionId}: {ex.Message}");
                    }
                }

                var analysisResult = await _plagiarismAnalyzer.AnalyzeAsync(
                    submissionId,
                    fileId,
                    assignmentId,
                    fileContent.Content,
                    currentSubmissionTime,
                    submissionInfos);

                report.PlagiarismDetected = analysisResult.PlagiarismDetected;
                report.PlagiarismScore = analysisResult.PlagiarismScore;
                report.Status = "analyzed";

                foreach (var matchedId in analysisResult.MatchedSubmissionIds)
                {
                    report.Matches.Add(new PlagiarismMatch
                    {
                        MatchedSubmissionId = matchedId,
                        SimilarityScore = analysisResult.PlagiarismScore
                    });
                }

                _context.Reports.Add(report);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Анализ подачи {submissionId} завершен");
                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при анализе подачи {submissionId}: {ex.Message}");
                report.Status = "error";
                report.ErrorMessage = ex.Message;

                _context.Reports.Add(report);
                await _context.SaveChangesAsync();

                throw;
            }
        }

        public async Task<AnalysisReport> GetReportAsync(int reportId)
        {
            try
            {
                var report = await _context.Reports
                    .Include(r => r.Matches)
                    .FirstOrDefaultAsync(r => r.ReportId == reportId);

                if (report == null)
                    throw new KeyNotFoundException($"Отчет с ID {reportId} не найден");

                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении отчета: {ex.Message}");
                throw;
            }
        }

        public async Task<AnalysisReport?> GetReportBySubmissionIdAsync(int submissionId)
        {
            try
            {
                var report = await _context.Reports
                    .Include(r => r.Matches)
                    .FirstOrDefaultAsync(r => r.SubmissionId == submissionId);

                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении отчета по submissionId: {ex.Message}");
                throw;
            }
        }

        public async Task<List<AnalysisReport>> GetAssignmentReportsAsync(int assignmentId)
        {
            try
            {
                return await _context.Reports
                    .Where(r => r.AssignmentId == assignmentId)
                    .OrderByDescending(r => r.AnalysisTimestamp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении отчетов задания: {ex.Message}");
                throw;
            }
        }

        private string ComputeHash(byte[] content)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(content);
                return Convert.ToHexString(hashBytes).ToLower();
            }
        }

        private string ExtractText(byte[] content)
        {
            try
            {
                return System.Text.Encoding.UTF8.GetString(content);
            }
            catch
            {
                return string.Empty;
            }
        }

        private HashSet<string> ComputeNgrams(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new HashSet<string>();

            var normalized = System.Text.RegularExpressions.Regex.Replace(text.ToLower(), @"[^\w\s]", " ");
            normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"\s+", " ");
            var words = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var ngrams = new HashSet<string>();

            for (int i = 0; i < words.Length - 1; i++)
            {
                ngrams.Add($"{words[i]} {words[i + 1]}");
            }

            return ngrams;
        }
    }
}

