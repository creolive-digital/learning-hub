import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Tool {
  id: number;
  name: string;
  slug: string;
  description: string;
  iconUrl?: string;
  isFeatured: boolean;
  sortOrder: number;
}

export interface ToolDetail extends Tool {
  htmlContent?: string;
}

@Injectable({ providedIn: 'root' })
export class ToolsService {
  private readonly apiUrl = `${environment.apiUrl}/tools`;
  constructor(private http: HttpClient) {}

  getTools(): Observable<Tool[]> { return this.http.get<Tool[]>(this.apiUrl); }
  getFeaturedTools(): Observable<Tool[]> { return this.http.get<Tool[]>(`${this.apiUrl}/featured`); }
  getTool(slug: string): Observable<ToolDetail> { return this.http.get<ToolDetail>(`${this.apiUrl}/${slug}`); }
}
