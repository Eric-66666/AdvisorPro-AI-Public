namespace AdvisorPro.Core.DTO.Ai
{
    public class AiRagQueryResponseDto
    {
        public string Answer { get; set; } = string.Empty;
        public List<AiRagSourceDto> Sources { get; set; } = new();
        public DateTime GeneratedAt { get; set; }
    }
}
