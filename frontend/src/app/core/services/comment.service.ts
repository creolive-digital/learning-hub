import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Comment, CreateComment } from '../models/comment.models';

@Injectable({ providedIn: 'root' })
export class CommentService {
  private readonly apiUrl = `${environment.apiUrl}/comments`;

  constructor(private http: HttpClient) {}

  getComments(params: { blogPostId?: number; lessonId?: number }): Observable<Comment[]> {
    return this.http.get<Comment[]>(this.apiUrl, { params: params as Record<string, string | number> });
  }

  createComment(dto: CreateComment): Observable<{ comment: Comment; message: string }> {
    return this.http.post<{ comment: Comment; message: string }>(this.apiUrl, dto);
  }
}
