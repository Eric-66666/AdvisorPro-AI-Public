import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { PortfolioSummary } from '../models/portfolio-summary.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class PortfolioService {
  private readonly apiBaseUrl = "http://localhost:5055/api/v1";

  constructor(private http: HttpClient) { }

  getPortfolioSummary(clientId: string): Observable<PortfolioSummary> {
    return this.http.get<PortfolioSummary>(`${this.apiBaseUrl}/portfolio/${clientId}/summary`);
  }
}
