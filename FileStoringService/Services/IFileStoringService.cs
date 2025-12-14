using FileStoringService.Models;

namespace FileStoringService.Services
{
    public interface IFileStoringService
    {
        Task<FileMetadata> UploadFileAsync(IFormFile file);
        Task<Submission> CreateSubmissionAsync(string studentName, int assignmentId, int fileId);
        Task<byte[]> GetFileContentAsync(int fileId);
        Task<FileMetadata> GetFileMetadataAsync(int fileId);
        Task<Submission> GetSubmissionAsync(int submissionId);
        Task<List<Submission>> GetAssignmentSubmissionsAsync(int assignmentId);
        Task<string> ComputeFileHashAsync(Stream stream);
    }
}

