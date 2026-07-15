import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ClientListItem, ClientDetail, CreateClientDto, UpdateClientDto } from '../models/client.model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ClientsService {
  private readonly apiBaseUrl = "http://localhost:5055/api/v1";

  constructor(private http: HttpClient) {
  }

  getClients(): Observable<ClientListItem[]> {
    return this.http.get<ClientListItem[]>(`${this.apiBaseUrl}/clients`);
  }

  getClientById(id: string): Observable<ClientDetail> {
    return this.http.get<ClientDetail>(`${this.apiBaseUrl}/clients/${id}`);
  }

  createClient(dto: CreateClientDto): Observable<ClientDetail> {
    return this.http.post<ClientDetail>(`${this.apiBaseUrl}/clients`, dto);
  }

  updateClient(id: string, dto: UpdateClientDto): Observable<void> {
    return this.http.put<void>(`${this.apiBaseUrl}/clients/${id}`, dto);
  }

  deleteClient(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiBaseUrl}/clients/${id}`);
  }
}
