import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { AuthResponse } from '../models/auth.model';

@Injectable({
  providedIn: 'root',
})
export class AuthStateService {
  private readonly currentUserSubject = new BehaviorSubject<AuthResponse | null>(this.getStoredUser());
  
    readonly currentUser$ = this.currentUserSubject.asObservable();
  
    private readonly loadingSubject = new BehaviorSubject<boolean>(false);
  
    readonly loading$ = this.loadingSubject.asObservable();
  
    private readonly errorSubject = new BehaviorSubject<string | null>(null);
  
    readonly error$ = this.errorSubject.asObservable();
  
    setUser(user: AuthResponse | null): void{
      this.currentUserSubject.next(user);
    }
  
    setLoading(loading: boolean): void{
      this.loadingSubject.next(loading);
    }
  
    setError(error: string | null): void {
      this.errorSubject.next(error);
    }
  
    clearError(): void {
      this.errorSubject.next(null);
    }

    private getStoredUser(): AuthResponse | null{
      const storedUser = localStorage.getItem('auth');

      if(!storedUser){
        return null;
      }

      try{
        return JSON.parse(storedUser) as AuthResponse;
      } catch {
        localStorage.removeItem('auth');
        return null;
      }
    }
}
