import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../../../core/services/auth.service';
import { environment } from '../../../../../environments/environment';

interface ContributorPost {
  id: number;
  title: string;
  slug: string;
  status: string;
  publishedAt: string | null;
  viewCount: number;
  reviewerFeedback: string | null;
}

@Component({
  selector: 'app-contributor-dashboard',
  standalone: false,
  templateUrl: './contributor-dashboard.component.html',
  styleUrls: ['./contributor-dashboard.component.scss'],
})
export class ContributorDashboardComponent implements OnInit {
  posts: ContributorPost[] = [];
  isLoading = true;
  displayedColumns = ['title', 'status', 'publishedAt', 'viewCount', 'actions'];

  constructor(private http: HttpClient, public authService: AuthService) {}

  ngOnInit(): void {
    this.http.get<ContributorPost[]>(`${environment.apiUrl}/contributor/my-posts`).subscribe({
      next: (p) => { this.posts = p; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }
}
