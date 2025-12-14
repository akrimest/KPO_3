using FileStoringService.Data;
using FileStoringService.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace FileStoringService.Services
{
    public class FileStoringService : IFileStoringService
    {
        private readonly FileStoringContext _context;
        private readonly ILogger<FileStoringService> _logger;
        private readonly string _uploadDir = "uploads";

        public FileStoringService(FileStoringContext context, ILogger<FileStoringService> logger)
        {
            _context = context;
            _logger = logger;
            Directory.CreateDirectory(_uploadDir);
        }

        public async Task<FileMetadata> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("Файл не может быть пустым");
            }

            if (file.Length > 50 * 1024 * 1024)
            {
                throw new ArgumentException("Размер файла превышает 50 MB");
            }

            if (string.IsNullOrWhiteSpace(file.FileName))
            {
                throw new ArgumentException("Имя файла не может быть пустым");
            }

            try
            {
                var fileId = Guid.NewGuid();
                var uniqueFileName = $"{fileId}_{Path.GetFileName(file.FileName)}";
                var filePath = Path.Combine(_uploadDir, uniqueFileName);

                Directory.CreateDirectory(_uploadDir);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                string contentHash;
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                {
                    contentHash = await ComputeFileHashAsync(stream);
                }

                var existingFile = await _context.Files
                    .FirstOrDefaultAsync(f => f.ContentHash == contentHash);
                
                if (existingFile != null)
                {
                    _logger.LogInformation($"Файл с таким же содержимым уже существует: {existingFile.FileId}");
                }

                var metadata = new FileMetadata
                {
                    FileName = file.FileName,
                    FilePath = filePath,
                    SizeBytes = file.Length,
                    ContentHash = contentHash,
                    UploadedAt = DateTime.UtcNow
                };

                _context.Files.Add(metadata);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Файл загружен: {file.FileName} (ID: {metadata.FileId}, Hash: {contentHash.Substring(0, 8)}...)");
                return metadata;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError($"Ошибка базы данных при загрузке файла: {ex.Message}");
                throw new InvalidOperationException("Не удалось сохранить файл в базу данных", ex);
            }
            catch (IOException ex)
            {
                _logger.LogError($"Ошибка ввода-вывода при загрузке файла: {ex.Message}");
                throw new InvalidOperationException("Не удалось сохранить файл на диск", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при загрузке файла: {ex.Message}");
                throw;
            }
        }

        public async Task<Submission> CreateSubmissionAsync(string studentName, int assignmentId, int fileId)
        {
            if (string.IsNullOrWhiteSpace(studentName))
            {
                throw new ArgumentException("Имя студента не может быть пустым");
            }

            if (assignmentId <= 0)
            {
                throw new ArgumentException("ID задания должен быть положительным числом");
            }

            if (fileId <= 0)
            {
                throw new ArgumentException("ID файла должен быть положительным числом");
            }

            try
            {
                var file = await _context.Files.FindAsync(fileId);
                if (file == null)
                {
                    throw new KeyNotFoundException($"Файл с ID {fileId} не найден");
                }

                if (!System.IO.File.Exists(file.FilePath))
                {
                    throw new FileNotFoundException($"Файл не найден по пути: {file.FilePath}");
                }

                var submission = new Submission
                {
                    FileId = fileId,
                    StudentName = studentName.Trim(),
                    AssignmentId = assignmentId,
                    SubmittedAt = DateTime.UtcNow
                };

                _context.Submissions.Add(submission);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Подача создана: SubmissionId={submission.SubmissionId}, Student={studentName}, AssignmentId={assignmentId}, FileId={fileId}");
                return submission;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (FileNotFoundException)
            {
                throw;
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError($"Ошибка базы данных при создании подачи: {ex.Message}");
                throw new InvalidOperationException("Не удалось сохранить подачу в базу данных", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при создании подачи: {ex.Message}");
                throw;
            }
        }

        public async Task<byte[]> GetFileContentAsync(int fileId)
        {
            try
            {
                var file = await _context.Files.FindAsync(fileId);
                if (file == null)
                    throw new KeyNotFoundException($"Файл с ID {fileId} не найден");

                if (!System.IO.File.Exists(file.FilePath))
                    throw new FileNotFoundException($"Файл не найден по пути: {file.FilePath}");

                return await System.IO.File.ReadAllBytesAsync(file.FilePath);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении содержимого файла: {ex.Message}");
                throw;
            }
        }

        public async Task<FileMetadata> GetFileMetadataAsync(int fileId)
        {
            var file = await _context.Files.FindAsync(fileId);
            if (file == null)
                throw new KeyNotFoundException($"Файл с ID {fileId} не найден");
            return file;
        }

        public async Task<Submission> GetSubmissionAsync(int submissionId)
        {
            var submission = await _context.Submissions
                .Include(s => s.File)
                .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

            if (submission == null)
                throw new KeyNotFoundException($"Подача с ID {submissionId} не найдена");

            return submission;
        }

        public async Task<List<Submission>> GetAssignmentSubmissionsAsync(int assignmentId)
        {
            return await _context.Submissions
                .Where(s => s.AssignmentId == assignmentId)
                .OrderBy(s => s.SubmittedAt)
                .ToListAsync();
        }

        public async Task<string> ComputeFileHashAsync(Stream stream)
        {
            using (var sha256 = SHA256.Create())
            {
                stream.Position = 0;
                var hashBytes = await Task.Run(() => sha256.ComputeHash(stream));
                return Convert.ToHexString(hashBytes).ToLower();
            }
        }
    }
}

