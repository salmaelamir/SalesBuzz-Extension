import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PublicApiClient, PublicApiRequestOptions } from 'salesbuzz-public-sdk';

@Injectable({ providedIn: 'root' })
export class HttpPublicApiClient extends PublicApiClient {
  constructor(private http: HttpClient) { super(); }

  private options(options?: PublicApiRequestOptions) {
    let headers = new HttpHeaders(options?.headers ?? {});
    if (options?.withAuth !== false) {
      const token = localStorage.getItem('salesbuzz_token');
      if (token) headers = headers.set('Authorization', `Bearer ${token}`);
    }
    let params = new HttpParams();
    Object.entries(options?.params ?? {}).forEach(([key, value]) => {
      if (value !== null && value !== undefined) params = params.set(key, String(value));
    });
    return { headers, params };
  }

  get<T>(url: string, options?: PublicApiRequestOptions): Observable<T> { return this.http.get<T>(url, this.options(options)); }
  post<T>(url: string, body: unknown, options?: PublicApiRequestOptions): Observable<T> { return this.http.post<T>(url, body, this.options(options)); }
  put<T>(url: string, body: unknown, options?: PublicApiRequestOptions): Observable<T> { return this.http.put<T>(url, body, this.options(options)); }
  patch<T>(url: string, body: unknown, options?: PublicApiRequestOptions): Observable<T> { return this.http.patch<T>(url, body, this.options(options)); }
  delete<T>(url: string, options?: PublicApiRequestOptions): Observable<T> { return this.http.delete<T>(url, this.options(options)); }
}
