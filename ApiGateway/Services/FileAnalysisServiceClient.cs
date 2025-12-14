using System.Text.Json;

namespace ApiGateway.Services
{
    public class FileAnalysisServiceClient : IFileAnalysisServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FileAnalysisServiceClient> _logger;

        public FileAnalysisServiceClient(HttpClient httpClient, ILogger<FileAnalysisServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<AnalysisReportResponseDto> AnalyzeAsync(int submissionId, int fileId, int assignmentId)
        {
            try
            {
                var request = new { submissionId, fileId, assignmentId };
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("api/analysis/analyze", content);

                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException(errorContent);
                }

                if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
                {
                    throw new HttpRequestException("File Analysis Service unavailable");
                }

                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var report = JsonSerializer.Deserialize<AnalysisReportResponseDto>(
                    jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (report == null)
                    throw new InvalidOperationException("Empty response from File Analysis Service.");

                return report;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error while calling FileAnalysisService");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling AnalyzeAsync");
                throw;
            }
        }

        public async Task<AnalysisReportResponseDto> GetReportBySubmissionIdAsync(int submissionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/analysis/submission/{submissionId}/report");

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new KeyNotFoundException($"Report for submissionId={submissionId} not found.");

                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var report = JsonSerializer.Deserialize<AnalysisReportResponseDto>(
                    jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (report == null)
                    throw new KeyNotFoundException($"Report for submissionId={submissionId} not found.");

                return report;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "HTTP error while calling FileAnalysisService");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling GetReportBySubmissionIdAsync");
                throw;
            }
        }

        public async Task<AssignmentAnalyticsDto> GetAssignmentReportsAsync(int assignmentId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/analysis/assignment/{assignmentId}/reports");
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<AssignmentAnalyticsDto>(
                    jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return result ?? new AssignmentAnalyticsDto { AssignmentId = assignmentId };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling GetAssignmentReportsAsync");
                throw;
            }
        }
    }
}
