import { Component, OnInit } from '@angular/core';
import { ProfileService, Dashboard } from '../../../../core/services/profile.service';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-profile-dashboard',
  standalone: false,
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss'],
})
export class ProfileDashboardComponent implements OnInit {
  dashboard: Dashboard | null = null;
  isLoading = true;

  constructor(private profileService: ProfileService, private auth: AuthService) {}

  ngOnInit(): void {
    this.profileService.getDashboard().subscribe({
      next: (d) => { this.dashboard = d; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }
}
