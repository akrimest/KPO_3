namespace ApiGateway.Services
{
    public interface IFileStoringServiceClient
    {
        Task<FileMetadataDto> UploadFileAsync(IFormFile file);
        Task<SubmissionDto> CreateSubmissionAsync(string studentName, int assignmentId, int fileId);
        Task<FileContentDto> GetFileContentAsync(int fileId);
        Task<SubmissionDto> GetSubmissionAsync(int submissionId);
        Task<FileMetadataDto> GetFileMetadataAsync(int fileId);
    }

    public class FileMetadataDto
    {
        public int FileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class SubmissionDto
    {
        public int SubmissionId { get; set; }
        public int FileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int AssignmentId { get; set; }
        public DateTime SubmittedAt { get; set; }
    }

    public class FileContentDto
    {
        public int FileId { get; set; }
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
    }
}

