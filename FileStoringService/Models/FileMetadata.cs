using System.Text.Json.Serialization;

namespace FileStoringService.Models
{
    public class FileMetadata
    {
        public int FileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long SizeBytes { get; set; }
        public string ContentHash { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }

        [JsonIgnore]
        public List<Submission> Submissions { get; set; } = new();
    }
}
