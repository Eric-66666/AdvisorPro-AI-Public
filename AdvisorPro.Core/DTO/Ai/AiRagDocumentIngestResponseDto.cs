namespace AdvisorPro.Core.DTO.Ai
{
    public class AiRagDocumentIngestResponseDto
    {
        public string DocumentId { get; set; } = string.Empty;
        public int ChunksStored { get; set; }
        public string SourceTitle { get; set; } = string.Empty;
    }
}
