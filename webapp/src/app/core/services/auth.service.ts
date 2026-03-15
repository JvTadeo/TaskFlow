import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { IAuthResponse, ILoginRequest, IRegisterRequest } from '../models/auth.model';
import { tap } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private apiUrl = 'http://localhost:5182/api/auth';

  // --- Register & Login ---
  public register(dto : IRegisterRequest) {
    return this.http.post<IAuthResponse>(`${this.apiUrl}/register`, dto).pipe(
      tap(response => this.saveSession(response))
    );
  }

  public login(dto: ILoginRequest) {
    return this.http.post<IAuthResponse>(`${this.apiUrl}/login`, dto).pipe(
      tap(response => this.saveSession(response))
    );
  }

  // --- Utils ---
  public logout() {
    localStorage.clear();
    this.router.navigate(['/login']);
  }

  public isAuthenticated(): boolean {
    return !!localStorage.getItem('token');
  }

  public getUserName() : string {
    return localStorage.getItem('name') || '';
  }

  // --- Private ---
  private saveSession(authResponse: IAuthResponse) {
    localStorage.setItem('token', authResponse.token);
    localStorage.setItem('name', authResponse.name);
    localStorage.setItem('email', authResponse.email);
  }
}
