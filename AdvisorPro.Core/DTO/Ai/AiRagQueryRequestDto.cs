namespace AdvisorPro.Core.DTO.Ai
{
    public class AiRagQueryRequestDto
    {
        public string Question { get; set; } = string.Empty;
        public int? TopK { get; set; }
    }
}
