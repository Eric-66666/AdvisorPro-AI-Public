namespace AdvisorPro.Core.DTO.Ai
{
    public class AiRagSourceDto
    {
        public string DocumentId { get; set; } = string.Empty;
        public string SourceTitle { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
    }
}
