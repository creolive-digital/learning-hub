import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Topic, TopicDetail, LessonDetail } from '../models/learn.models';

@Injectable({ providedIn: 'root' })
export class LearnService {
  private readonly apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getTopics(language?: string): Observable<Topic[]> {
    const params: Record<string, string> = {};
    if (language) params['language'] = language;
    return this.http.get<Topic[]>(`${this.apiUrl}/topics`, { params });
  }

  getTopicBySlug(slug: string): Observable<TopicDetail> {
    return this.http.get<TopicDetail>(`${this.apiUrl}/topics/${slug}`);
  }

  getLessonBySlug(slug: string): Observable<{ lesson: LessonDetail; isPremiumGated: boolean }> {
    return this.http.get<{ lesson: LessonDetail; isPremiumGated: boolean }>(`${this.apiUrl}/lessons/${slug}`);
  }

  trackProgress(lessonId: number, isCompleted = true): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.apiUrl}/progress`, { lessonId, isCompleted });
  }
}
