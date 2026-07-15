using System.Net.Http.Json;
using AdvisorPro.Core.DTO.Ai;
using AdvisorPro.Core.Interfaces.Ai;

namespace AdvisorPro.Infrastructure.Services.Ai
{
    public class AiServiceClient : IAiServiceClient
    {
        private readonly HttpClient _httpClient;

        public AiServiceClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<AiClientSummaryResponseDto> GenerateClientSummaryAsync(
            AiClientSummaryRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<AiClientSummaryRequestDto, AiClientSummaryResponseDto>(
                "llm/client-summary",
                request,
                cancellationToken);
        }

        public async Task<AiRagDocumentIngestResponseDto> IngestRagDocumentAsync(
            AiRagDocumentIngestInternalRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<AiRagDocumentIngestInternalRequestDto, AiRagDocumentIngestResponseDto>(
                "rag/documents/ingest",
                request,
                cancellationToken);
        }

        public async Task<AiRagQueryResponseDto> QueryRagAsync(
            AiRagQueryInternalRequestDto request,
            CancellationToken cancellationToken = default)
        {
            return await PostAsync<AiRagQueryInternalRequestDto, AiRagQueryResponseDto>(
                "rag/query",
                request,
                cancellationToken);
        }

        private async Task<TResponse> PostAsync<TRequest, TResponse>(
            string path,
            TRequest request,
            CancellationToken cancellationToken)
        {
            using var response = await _httpClient.PostAsJsonAsync(
                path,
                request,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"AI service returned HTTP {(int)response.StatusCode}.",
                    null,
                    response.StatusCode);
            }

            var result = await response.Content.ReadFromJsonAsync<TResponse>(
                cancellationToken);

            return result ?? throw new InvalidOperationException("AI service returned an empty response.");
        }
    }
}
