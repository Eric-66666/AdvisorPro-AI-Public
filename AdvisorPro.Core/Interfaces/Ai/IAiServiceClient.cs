using AdvisorPro.Core.DTO.Ai;

namespace AdvisorPro.Core.Interfaces.Ai
{
    public interface IAiServiceClient
    {
        Task<AiClientSummaryResponseDto> GenerateClientSummaryAsync(
            AiClientSummaryRequestDto request,
            CancellationToken cancellationToken = default);

        Task<AiRagDocumentIngestResponseDto> IngestRagDocumentAsync(
            AiRagDocumentIngestInternalRequestDto request,
            CancellationToken cancellationToken = default);

        Task<AiRagQueryResponseDto> QueryRagAsync(
            AiRagQueryInternalRequestDto request,
            CancellationToken cancellationToken = default);
    }
}
