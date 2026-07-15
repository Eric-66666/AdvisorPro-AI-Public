namespace AdvisorPro.Core.DTO.Ai
{
    public class AiRagQueryInternalRequestDto
    {
        public string Question { get; set; } = string.Empty;
        public string ClientId { get; set; } = string.Empty;
        public string AdvisorId { get; set; } = string.Empty;
        public int TopK { get; set; } = 4;
    }
}
