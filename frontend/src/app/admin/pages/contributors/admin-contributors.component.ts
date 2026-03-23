import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';
import { environment } from '../../../../environments/environment';

interface ContributorApp {
  id: number;
  userId: string;
  userEmail: string;
  userName: string;
  motivation: string;
  sampleWorkUrl: string | null;
  status: string;
  createdAt: string;
  adminNote: string | null;
  reviewedAt: string | null;
}

@Component({
  selector: 'app-admin-contributors',
  standalone: false,
  templateUrl: './admin-contributors.component.html',
  styleUrls: ['./admin-contributors.component.scss'],
})
export class AdminContributorsComponent implements OnInit {
  applications: ContributorApp[] = [];
  isLoading = true;
  displayedColumns = ['user', 'motivation', 'sampleWork', 'status', 'date', 'actions'];

  constructor(private http: HttpClient, private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.isLoading = true;
    this.http.get<ContributorApp[]>(`${environment.apiUrl}/contributor/applications`).subscribe({
      next: (a) => { this.applications = a; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  review(app: ContributorApp, approve: boolean): void {
    const adminNote = approve ? null : prompt('Optional rejection note:');
    this.http.put(`${environment.apiUrl}/contributor/applications/${app.id}/review`, {
      approve,
      adminNote,
    }).subscribe({
      next: () => {
        app.status = approve ? 'Approved' : 'Rejected';
        this.snackBar.open(approve ? 'Approved! User granted Contributor role.' : 'Application rejected.', 'Close', { duration: 3000 });
      },
      error: () => this.snackBar.open('Failed to review.', 'Close', { duration: 3000 }),
    });
  }

  promoteEditor(userId: string): void {
    if (!confirm('Promote this contributor to Editor?')) return;
    this.http.post(`${environment.apiUrl}/contributor/${userId}/promote-editor`, {}).subscribe({
      next: () => this.snackBar.open('User promoted to Editor!', 'Close', { duration: 3000 }),
      error: (err) => this.snackBar.open(err?.error?.message || 'Failed.', 'Close', { duration: 3000 }),
    });
  }
}
