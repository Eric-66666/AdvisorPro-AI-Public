import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInvestmentDto, Investment, UpdateInvestmentDto } from '../models/investment.model';

@Injectable({
  providedIn: 'root',
})
export class InvestmentsService {
  private readonly apiBaseUrl = "http://localhost:5055/api/v1";

  constructor(private http: HttpClient) { }

  getInvestmentsByClient(clientId: string): Observable<Investment[]> {
    return this.http.get<Investment[]>(`${this.apiBaseUrl}/investments/by-client/${clientId}`);
  }

  getInvestmentById(id: string): Observable<Investment> {
    return this.http.get<Investment>(`${this.apiBaseUrl}/investments/${id}`);
  }

  createInvestment(dto: CreateInvestmentDto): Observable<Investment> {
    return this.http.post<Investment>(`${this.apiBaseUrl}/investments`, dto);
  }

  updateInvestment(id: string, dto: UpdateInvestmentDto): Observable<void> {
    return this.http.put<void>(`${this.apiBaseUrl}/investments/${id}`, dto);
  }

  deleteInvestment(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiBaseUrl}/investments/${id}`);
  }
}
