using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace FileAnalysisService.Services
{
    public class PlagiarismAnalyzer : IPlagiarismAnalyzer
    {
        private readonly ILogger<PlagiarismAnalyzer> _logger;
        private const int JACCARD_SIMILARITY_THRESHOLD = 70;

        public PlagiarismAnalyzer(ILogger<PlagiarismAnalyzer> logger)
        {
            _logger = logger;
        }

        public async Task<PlagiarismAnalysisResult> AnalyzeAsync(
            int submissionId,
            int fileId,
            int assignmentId,
            byte[] fileContent,
            DateTime currentSubmissionTime,
            List<SubmissionInfo> previousSubmissions)
        {
            return await Task.Run(() =>
            {
                _logger.LogInformation($"Начало анализа подачи {submissionId}");

                var result = new PlagiarismAnalysisResult();

                try
                {
                var text = ExtractText(fileContent);
                if (string.IsNullOrWhiteSpace(text))
                {
                    _logger.LogWarning($"Текст не найден в файле {fileId}");
                    return result;
                }

                var currentNgrams = ComputeTextSignature(text);
                var currentHash = ComputeHash(text);

                var earlierSubmissions = previousSubmissions
                    .Where(s => s.SubmissionId != submissionId && s.SubmittedAt < currentSubmissionTime)
                    .OrderBy(s => s.SubmittedAt)
                    .ToList();

                if (earlierSubmissions.Count == 0)
                {
                    _logger.LogInformation($"Нет более ранних подач для сравнения (подача {submissionId})");
                    result.PlagiarismDetected = false;
                    result.PlagiarismScore = 0;
                    return result;
                }

                _logger.LogInformation($"Сравниваем подачу {submissionId} с {earlierSubmissions.Count} более ранними подачами");

                var identicalMatch = earlierSubmissions.FirstOrDefault(s => s.ContentHash == currentHash);

                if (identicalMatch != null)
                {
                    result.PlagiarismDetected = true;
                    result.PlagiarismScore = 100;
                    result.MatchedSubmissionIds.Add(identicalMatch.SubmissionId);
                    _logger.LogWarning($"ПЛАГИАТ (100%): Идентичное содержимое в подаче {submissionId} (совпадение с более ранней подачей {identicalMatch.SubmissionId} от {identicalMatch.StudentName})");
                    return result;
                }

                var maxSimilarity = 0.0;
                var maxMatch = -1;

                foreach (var submission in earlierSubmissions)
                {
                    var similarity = ComputeJaccardSimilarity(currentNgrams, submission.Ngrams);

                    if (similarity > maxSimilarity)
                    {
                        maxSimilarity = similarity;
                        maxMatch = submission.SubmissionId;
                    }
                }

                var similarityPercent = (int)Math.Round(maxSimilarity);

                if (maxSimilarity >= JACCARD_SIMILARITY_THRESHOLD && maxMatch != -1)
                {
                    result.PlagiarismDetected = true;
                    result.PlagiarismScore = similarityPercent;
                    result.MatchedSubmissionIds.Add(maxMatch);
                    var matchedSubmission = earlierSubmissions.First(s => s.SubmissionId == maxMatch);
                    _logger.LogWarning($"ПЛАГИАТ ({similarityPercent}%): Сходство в подаче {submissionId} с более ранней подачей {maxMatch} от {matchedSubmission.StudentName}");
                }
                else
                {
                    result.PlagiarismDetected = false;
                    result.PlagiarismScore = similarityPercent;
                    _logger.LogInformation($"Плагиат не обнаружен в подаче {submissionId} (максимальное сходство: {similarityPercent}%)");
                }

                    _logger.LogInformation($"Анализ подачи {submissionId} завершен");
                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Ошибка при анализе: {ex.Message}");
                    return result;
                }
            });
        }

        private string ExtractText(byte[] fileContent)
        {
            try
            {
                return Encoding.UTF8.GetString(fileContent);
            }
            catch
            {
                return string.Empty;
            }
        }

        private string ComputeHash(string text)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(text));
                return Convert.ToHexString(hashBytes).ToLower();
            }
        }

        private HashSet<string> ComputeTextSignature(string text)
        {
            var normalized = Regex.Replace(text.ToLower(), @"[^\w\s]", " ");
            normalized = Regex.Replace(normalized, @"\s+", " ");
            var words = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var ngrams = new HashSet<string>();

            for (int i = 0; i < words.Length - 1; i++)
            {
                ngrams.Add($"{words[i]} {words[i + 1]}");
            }

            return ngrams;
        }

        private double ComputeJaccardSimilarity(HashSet<string> set1, HashSet<string> set2)
        {
            if (set1.Count == 0 && set2.Count == 0) return 100.0;
            if (set1.Count == 0 || set2.Count == 0) return 0.0;

            var intersection = set1.Intersect(set2).Count();
            var union = set1.Union(set2).Count();

            if (union == 0) return 0.0;

            return (double)intersection / union * 100.0;
        }
    }
}

