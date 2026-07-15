export interface AiClientSummaryResponse {
  summary: string;
  keyInsights: string[];
  riskWarnings: string[];
  suggestedNextSteps: string[];
  generatedAt: string;
}
