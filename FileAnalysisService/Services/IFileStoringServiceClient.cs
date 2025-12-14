namespace FileAnalysisService.Services
{
    public interface IFileStoringServiceClient
    {
        Task<FileContentDto> GetFileContentAsync(int fileId);
        Task<SubmissionDto> GetSubmissionAsync(int submissionId);
        Task<List<SubmissionDto>> GetAssignmentSubmissionsAsync(int assignmentId);
    }

    public class FileContentDto
    {
        public int FileId { get; set; }
        public byte[] Content { get; set; } = Array.Empty<byte>();
        public string FileName { get; set; } = string.Empty;
    }

    public class SubmissionDto
    {
        public int SubmissionId { get; set; }
        public int FileId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int AssignmentId { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}

