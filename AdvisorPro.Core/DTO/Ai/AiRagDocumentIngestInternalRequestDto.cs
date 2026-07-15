namespace AdvisorPro.Core.DTO.Ai
{
    public class AiRagDocumentIngestInternalRequestDto
    {
        public string DocumentId { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string AdvisorId { get; set; } = string.Empty;
        public string SourceTitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}
