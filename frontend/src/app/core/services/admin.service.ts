import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AdminStats {
  totalUsers: number; totalTopics: number; totalLessons: number;
  totalBlogPosts: number; totalPendingPosts: number; totalPendingComments: number;
  totalTools: number; totalActiveSubscriptions: number;
}

export interface AdminUser {
  id: string; email: string; fullName: string; role: string;
  isEmailVerified: boolean; createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class AdminService {
  private readonly apiUrl = `${environment.apiUrl}/admin`;
  constructor(private http: HttpClient) {}

  getStats(): Observable<AdminStats> { return this.http.get<AdminStats>(`${this.apiUrl}/stats`); }
  getUsers(): Observable<AdminUser[]> { return this.http.get<AdminUser[]>(`${this.apiUrl}/users`); }
  updateUserRole(userId: string, role: string): Observable<any> { return this.http.put(`${this.apiUrl}/users/${userId}/role`, { role }); }

  getTopics(): Observable<any[]> { return this.http.get<any[]>(`${this.apiUrl}/topics`); }
  createTopic(dto: any): Observable<any> { return this.http.post(`${this.apiUrl}/topics`, dto); }
  updateTopic(id: number, dto: any): Observable<any> { return this.http.put(`${this.apiUrl}/topics/${id}`, dto); }
  deleteTopic(id: number): Observable<any> { return this.http.delete(`${this.apiUrl}/topics/${id}`); }

  getLessons(): Observable<any[]> { return this.http.get<any[]>(`${this.apiUrl}/lessons`); }
  createLesson(dto: any): Observable<any> { return this.http.post(`${this.apiUrl}/lessons`, dto); }
  updateLesson(id: number, dto: any): Observable<any> { return this.http.put(`${this.apiUrl}/lessons/${id}`, dto); }
  deleteLesson(id: number): Observable<any> { return this.http.delete(`${this.apiUrl}/lessons/${id}`); }

  getBlogPosts(page = 1): Observable<any> { return this.http.get(`${this.apiUrl}/blog?page=${page}&pageSize=20`); }
  publishPost(id: number): Observable<any> { return this.http.put(`${this.apiUrl}/blog/${id}/publish`, {}); }
  returnPost(id: number, feedback: string): Observable<any> { return this.http.put(`${this.apiUrl}/blog/${id}/return`, { feedback }); }
  rejectPost(id: number, feedback: string): Observable<any> { return this.http.put(`${this.apiUrl}/blog/${id}/reject`, { feedback }); }
  deletePost(id: number): Observable<any> { return this.http.delete(`${this.apiUrl}/blog/${id}`); }

  getTools(): Observable<any[]> { return this.http.get<any[]>(`${this.apiUrl}/tools`); }
  createTool(dto: any): Observable<any> { return this.http.post(`${this.apiUrl}/tools`, dto); }
  updateTool(id: number, dto: any): Observable<any> { return this.http.put(`${this.apiUrl}/tools/${id}`, dto); }
  deleteTool(id: number): Observable<any> { return this.http.delete(`${this.apiUrl}/tools/${id}`); }

  getPendingComments(): Observable<any[]> { return this.http.get<any[]>(`${this.apiUrl}/comments`); }
  moderateComment(id: number, action: string): Observable<any> { return this.http.put(`${this.apiUrl}/comments/${id}/${action}`, {}); }
}
