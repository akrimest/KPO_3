using System.Text.Json;

namespace ApiGateway.Services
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

        public async Task<FileMetadataDto> UploadFileAsync(IFormFile file)
        {
            try
            {
                using (var content = new MultipartFormDataContent())
                {
                    var fileContent = new StreamContent(file.OpenReadStream());
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
                    content.Add(fileContent, "file", file.FileName);

                    var response = await _httpClient.PostAsync("/api/files/upload", content);
                    
                    if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        throw new InvalidOperationException($"Ошибка валидации файла: {errorContent}");
                    }
                    
                    response.EnsureSuccessStatusCode();

                    var jsonContent = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<FileMetadataDto>(jsonContent, 
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    
                    if (result == null)
                        throw new InvalidOperationException("Не удалось десериализовать ответ от File Storing Service");
                    
                    return result;
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"HTTP ошибка при загрузке файла: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при загрузке файла: {ex.Message}");
                throw;
            }
        }

        public async Task<SubmissionDto> CreateSubmissionAsync(string studentName, int assignmentId, int fileId)
        {
            try
            {
                var request = new { studentName, assignmentId, fileId };
                var json = JsonSerializer.Serialize(request);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/submissions", content);
                
                if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new InvalidOperationException($"Ошибка валидации при создании подачи: {errorContent}");
                }
                
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new KeyNotFoundException($"Файл с ID {fileId} не найден");
                }
                
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<SubmissionDto>(jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (result == null)
                    throw new InvalidOperationException("Не удалось десериализовать ответ от File Storing Service");
                
                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"HTTP ошибка при создании подачи: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при создании подачи: {ex.Message}");
                throw;
            }
        }

        public async Task<FileContentDto> GetFileContentAsync(int fileId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/files/{fileId}/content");
                response.EnsureSuccessStatusCode();

                var bytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = response.Content.Headers.ContentDisposition?.FileName?.Trim('\"') ?? $"file-{fileId}";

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
                
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new KeyNotFoundException($"Подача с ID {submissionId} не найдена");
                }
                
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<SubmissionDto>(jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (result == null)
                    throw new KeyNotFoundException($"Подача с ID {submissionId} не найдена");
                
                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"HTTP ошибка при получении подачи {submissionId}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении подачи: {ex.Message}");
                throw;
            }
        }

        public async Task<FileMetadataDto> GetFileMetadataAsync(int fileId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/files/{fileId}/metadata");
                
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new KeyNotFoundException($"Файл с ID {fileId} не найден");
                }
                
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<FileMetadataDto>(jsonContent,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                
                if (result == null)
                    throw new KeyNotFoundException($"Файл с ID {fileId} не найден");
                
                return result;
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError($"HTTP ошибка при получении метаданных файла {fileId}: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении метаданных файла: {ex.Message}");
                throw;
            }
        }
    }
}

