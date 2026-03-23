import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { BlogPostDetail, BlogPageResponse, BlogCategory } from '../models/blog.models';

@Injectable({ providedIn: 'root' })
export class BlogService {
  private readonly apiUrl = `${environment.apiUrl}/blog`;

  constructor(private http: HttpClient) {}

  getPosts(params: {
    page?: number;
    pageSize?: number;
    category?: string;
    language?: string;
  } = {}): Observable<BlogPageResponse> {
    const queryParams: Record<string, string | number> = {};
    if (params.page) queryParams['page'] = params.page;
    if (params.pageSize) queryParams['pageSize'] = params.pageSize;
    if (params.category) queryParams['category'] = params.category;
    if (params.language) queryParams['language'] = params.language;
    return this.http.get<BlogPageResponse>(this.apiUrl, { params: queryParams as Record<string, string> });
  }

  getPost(slug: string): Observable<BlogPostDetail> {
    return this.http.get<BlogPostDetail>(`${this.apiUrl}/${slug}`);
  }

  markRead(id: number): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/${id}/read`, {});
  }

  getCategories(): Observable<BlogCategory[]> {
    return this.http.get<BlogCategory[]>(`${this.apiUrl}/categories`);
  }
}
