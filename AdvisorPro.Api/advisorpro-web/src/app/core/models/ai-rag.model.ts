export interface AiRagDocumentIngestRequest {
  sourceTitle: string;
  text: string;
}

export interface AiRagDocumentIngestResponse {
  documentId: string;
  chunksStored: number;
  sourceTitle: string;
}

export interface AiRagQueryRequest {
  question: string;
  topK?: number;
}

export interface AiRagSource {
  documentId: string;
  sourceTitle: string;
  chunkIndex: number;
}

export interface AiRagQueryResponse {
  answer: string;
  sources: AiRagSource[];
  generatedAt: string;
}
