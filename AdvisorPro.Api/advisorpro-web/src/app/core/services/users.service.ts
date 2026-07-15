import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateUserRequest, UserListItem } from '../models/user.model';
import { API_BASE_URL } from '../config/api.config';

@Injectable({
  providedIn: 'root',
})
export class UsersService {

  constructor(private http: HttpClient) { }

  getUsers(): Observable<UserListItem[]> {
    return this.http.get<UserListItem[]>(`${API_BASE_URL}/users`);
  }

  createUser(request: CreateUserRequest): Observable<void> {
    return this.http.post<void>(`${API_BASE_URL}/users`, request);
  }
}
