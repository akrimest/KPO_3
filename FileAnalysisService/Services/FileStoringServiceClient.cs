using System.Text.Json;

namespace FileAnalysisService.Services
{
    public class FileStoringServiceClient : IFileStoringServiceClient
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<FileStoringServiceClient> _logger;

        public FileStoringServiceClient(HttpClient httpClient, ILogger<FileStoringServiceClient> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<FileContentDto> GetFileContentAsync(int fileId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/files/{fileId}/content");
                response.EnsureSuccessStatusCode();

                var bytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('\"')
                    ?? $"file-{fileId}";

                return new FileContentDto
                {
                    FileId = fileId,
                    Content = bytes,
                    FileName = fileName
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении содержимого файла: {ex.Message}");
                throw;
            }
        }

        public async Task<SubmissionDto> GetSubmissionAsync(int submissionId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/submissions/{submissionId}");
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<SubmissionDto>(jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (result == null)
                    throw new KeyNotFoundException($"Подача с ID {submissionId} не найдена");
                
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении подачи: {ex.Message}");
                throw;
            }
        }

        public async Task<List<SubmissionDto>> GetAssignmentSubmissionsAsync(int assignmentId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/submissions/assignment/{assignmentId}");
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var submissions = JsonSerializer.Deserialize<List<SubmissionDto>>(jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                return submissions ?? new List<SubmissionDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении подач задания: {ex.Message}");
                throw;
            }
        }
    }
}

