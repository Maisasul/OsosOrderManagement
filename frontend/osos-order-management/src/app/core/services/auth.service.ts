import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { AuthStateService } from './auth-state.service';
import { AuthResponse, LoginRequest, RegisterRequest } from '../models/auth.model';
import { catchError, finalize, Observable, tap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';


@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly apiUrl = `${environment.apiUrl}/Auth`;

  constructor(
    private readonly http: HttpClient,
    private readonly authState: AuthStateService
  ){}

  login(data: LoginRequest): Observable<AuthResponse> {
    this.authState.clearError();
    this.authState.setLoading(true);

    return this.http
      .post<AuthResponse>(`${this.apiUrl}/login`, data)
      .pipe(
        tap(response => {
          localStorage.setItem(
            'auth',
            JSON.stringify(response)
          );
          this.authState.setUser(response);
        }),

        catchError(error => {
          const message = error.error?.message ?? 'Invalid email or password';
          this.authState.setError(message);
          return throwError(() => error);
        }),
        finalize(() => {this.authState.setLoading(false);})
      );
  }

  register(data: RegisterRequest): Observable<AuthResponse>{
    this.authState.clearError();
    this.authState.setLoading(true);

    return this.http
      .post<AuthResponse>(`${this.apiUrl}/register`, data)
      .pipe(
        catchError(error => {
          const message = error.error?.message ?? 'Registration faild';
          this.authState.setError(message);
          return throwError(() => error);
        }),
        finalize(() => {this.authState.setLoading(false);})
      );
  }

  logout(): void{
    localStorage.removeItem('auth');
    this.authState.setUser(null);
    this.authState.clearError();
  }

  getToken(): string | null {
    const storedUser = localStorage.getItem('auth');
    
    if(!storedUser)
    {
      return null;
    }

    try{
      const user = JSON.parse(storedUser) as AuthResponse;
      return user.token;
    } catch {
      localStorage.removeItem('auth');
      return null;
    }
  }

  getCurrentUser(): AuthResponse | null{
    const stroedUser = localStorage.getItem('auth');
    if(!stroedUser)
    {
      return null;
    }
    try{
      return JSON.parse(stroedUser) as AuthResponse;
    }catch {
      localStorage.removeItem('auth');
      return null;
    }
  }
  
  isAuthenticated(): boolean{
    return !!this.getToken();
  }
}
