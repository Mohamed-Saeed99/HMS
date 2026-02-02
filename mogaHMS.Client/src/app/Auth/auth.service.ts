import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { User } from '../Models/HMS/user';
import { ErrorResponseModel } from '../Models/Generics/ErrorResponseModel';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  baseUrl = environment.baseUrl;
  private allowedPagesCache = new Map<string, Observable<any>>();

  constructor(private http: HttpClient) {}

  login(data: { email: string; password: string }): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}Auth/Login`, data).pipe(
      tap((response) => {
        if (response?.isSuccess && response.result?.token) {
          const user = response.result;

          sessionStorage.setItem('userId', user.userId);
          sessionStorage.setItem('token', user.token);
          sessionStorage.setItem('userName', user.userName ?? '');
          sessionStorage.setItem('fullName', user.fullName ?? '');
          sessionStorage.setItem('role', user.role);
          sessionStorage.setItem('pages', user.pages.join(','));
          sessionStorage.setItem('features', user.features.join(','));
        }
      }),
    );
  }

  register(data: any) {
    return this.http.post<ErrorResponseModel<string>>(
      `${this.baseUrl}Auth/register`,
      data,
    );
  }

  getUserFromSession(): User | null {
    const user = sessionStorage.getItem('user');
    return user ? JSON.parse(user) : null;
  }

  logout(): void {
    sessionStorage.clear();
  }
  getToken(): string | null {
    return sessionStorage.getItem('token');
  }

  checkUserAllowed(pageName: string): boolean {
    const pagesStr = sessionStorage.getItem('pages');
    if (!pagesStr) return false;

    return pagesStr.split(',').includes(pageName);
  }

  isInRole(...roles: string[]): boolean {
    const role = sessionStorage.getItem('role');
    if (!role) return false;

    return roles.includes(role);
  }

  get features(): string[] {
    const f = sessionStorage.getItem('features');
    return f ? f.split(',') : [];
  }

  hasFeature(feature: string): boolean {
    if (this.hasFullAccess()) return true;
    return this.features.includes(feature);
  }

  hasAnyFeature(features: string[]): boolean {
    if (this.hasFullAccess()) return true;
    return features.some((f) => this.features.includes(f));
  }
  hasFullAccess(): boolean {
    return this.features.includes('FullAccess');
  }

  //
  forgetPassword(data: any) {
    return this.http.post<any>(`${this.baseUrl}Auth/forget-password`, data);
  }
  resetPassword(data: any) {
    return this.http.post<any>(`${this.baseUrl}Auth/reset-password`, data);
  }
}
