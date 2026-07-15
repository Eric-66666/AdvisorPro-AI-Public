import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import { AiClientSummaryResponse } from '../models/ai-summary.model';
import {
  AiRagDocumentIngestRequest,
  AiRagDocumentIngestResponse,
  AiRagQueryRequest,
  AiRagQueryResponse
} from '../models/ai-rag.model';

@Injectable({
  providedIn: 'root',
})
export class AiService {
  constructor(private http: HttpClient) { }

  generateClientSummary(clientId: string): Observable<AiClientSummaryResponse> {
    return this.http.post<AiClientSummaryResponse>(
      `${API_BASE_URL}/ai/clients/${clientId}/summary`,
      {}
    );
  }

  ingestRagDocument(
    clientId: string,
    request: AiRagDocumentIngestRequest
  ): Observable<AiRagDocumentIngestResponse> {
    return this.http.post<AiRagDocumentIngestResponse>(
      `${API_BASE_URL}/ai/clients/${clientId}/documents/ingest`,
      request
    );
  }

  queryRag(clientId: string, request: AiRagQueryRequest): Observable<AiRagQueryResponse> {
    return this.http.post<AiRagQueryResponse>(
      `${API_BASE_URL}/ai/clients/${clientId}/rag/query`,
      request
    );
  }
}
