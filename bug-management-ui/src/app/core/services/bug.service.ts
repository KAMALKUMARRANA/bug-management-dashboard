import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Bug, CreateBug, UpdateBug, BugSummary } from '../models/bug.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class BugService {
  private readonly apiUrl = `${environment.apiUrl}/bugs`;

  constructor(private http: HttpClient) {}

  getAll(statusId?: number): Observable<Bug[]> {
    let params = new HttpParams();
    if (statusId != null) params = params.set('status', statusId);
    return this.http.get<Bug[]>(this.apiUrl, { params });
  }

  getSummary(): Observable<BugSummary> {
    return this.http.get<BugSummary>(`${this.apiUrl}/summary`);
  }

  getById(id: number): Observable<Bug> {
    return this.http.get<Bug>(`${this.apiUrl}/${id}`);
  }

  create(payload: CreateBug): Observable<Bug> {
    return this.http.post<Bug>(this.apiUrl, payload);
  }

  update(id: number, payload: UpdateBug): Observable<Bug> {
    return this.http.put<Bug>(`${this.apiUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
