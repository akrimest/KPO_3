namespace FileAnalysisService.Models
{
    public class PlagiarismMatch
    {
        public int MatchId { get; set; }
        public int ReportId { get; set; }
        public int MatchedSubmissionId { get; set; }
        public int SimilarityScore { get; set; }

        public AnalysisReport Report { get; set; } = null!;
    }
}

