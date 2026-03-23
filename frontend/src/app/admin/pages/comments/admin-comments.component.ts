import { Component, OnInit } from '@angular/core';
import { AdminService } from '../../../core/services/admin.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-admin-comments',
  standalone: false,
  templateUrl: './admin-comments.component.html',
  styleUrls: ['./admin-comments.component.scss'],
})
export class AdminCommentsComponent implements OnInit {
  comments: any[] = [];
  isLoading = true;
  displayedColumns = ['author', 'content', 'context', 'date', 'actions'];

  constructor(private adminService: AdminService, private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.loadComments();
  }

  loadComments(): void {
    this.isLoading = true;
    this.adminService.getPendingComments().subscribe({
      next: (c) => { this.comments = c; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  moderate(id: number, action: 'approve' | 'reject' | 'spam'): void {
    this.adminService.moderateComment(id, action).subscribe({
      next: () => {
        this.comments = this.comments.filter(c => c.id !== id);
        this.snackBar.open(`Comment ${action}d.`, 'Close', { duration: 3000 });
      },
      error: () => this.snackBar.open('Failed to moderate comment.', 'Close', { duration: 3000 }),
    });
  }
}
