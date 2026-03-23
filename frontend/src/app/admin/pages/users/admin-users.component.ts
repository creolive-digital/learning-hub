import { Component, OnInit } from '@angular/core';
import { AdminService, AdminUser } from '../../../core/services/admin.service';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-admin-users',
  standalone: false,
  templateUrl: './admin-users.component.html',
  styleUrls: ['./admin-users.component.scss'],
})
export class AdminUsersComponent implements OnInit {
  users: AdminUser[] = [];
  isLoading = true;
  displayedColumns = ['email', 'fullName', 'role', 'verified', 'createdAt', 'actions'];
  roles = ['RegisteredUser', 'PremiumUser', 'Contributor', 'Editor', 'Admin'];

  constructor(private adminService: AdminService, private snackBar: MatSnackBar) {}

  ngOnInit(): void {
    this.adminService.getUsers().subscribe({
      next: (u) => { this.users = u; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }

  updateRole(userId: string, role: string): void {
    this.adminService.updateUserRole(userId, role).subscribe({
      next: () => this.snackBar.open('Role updated!', 'Close', { duration: 3000 }),
      error: () => this.snackBar.open('Failed to update role.', 'Close', { duration: 3000 }),
    });
  }
}
