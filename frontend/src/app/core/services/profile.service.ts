import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface UserProfile {
  id: string; firstName: string; lastName: string; fullName: string;
  email: string; bio?: string; avatarUrl?: string;
  role: string; preferredLanguage: string; createdAt: string;
}

export interface Dashboard {
  user: UserProfile; totalLessonsCompleted: number; totalBlogPostsRead: number; totalComments: number;
  subscription?: SubscriptionInfo;
}

export interface LearningProgress {
  topicId: number; topicTitle: string; topicSlug: string;
  totalLessons: number; completedLessons: number; progressPercent: number;
}

export interface SubscriptionInfo {
  plan: string; status: string; expiresAt?: string; provider?: string;
}

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly apiUrl = `${environment.apiUrl}/profile`;
  constructor(private http: HttpClient) {}

  getDashboard(): Observable<Dashboard> { return this.http.get<Dashboard>(`${this.apiUrl}/dashboard`); }
  getProgress(): Observable<LearningProgress[]> { return this.http.get<LearningProgress[]>(`${this.apiUrl}/progress`); }
  getReadingHistory(): Observable<any[]> { return this.http.get<any[]>(`${this.apiUrl}/reading-history`); }
  getProfile(): Observable<UserProfile> { return this.http.get<UserProfile>(this.apiUrl); }
  updateProfile(dto: Partial<UserProfile>): Observable<UserProfile> { return this.http.put<UserProfile>(this.apiUrl, dto); }
  getSubscription(): Observable<SubscriptionInfo> { return this.http.get<SubscriptionInfo>(`${this.apiUrl}/subscription`); }
}
