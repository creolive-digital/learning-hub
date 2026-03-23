import { Component, OnInit } from '@angular/core';
import { ProfileService, LearningProgress } from '../../../../core/services/profile.service';

@Component({
  selector: 'app-profile-progress',
  standalone: false,
  templateUrl: './progress.component.html',
  styleUrls: ['./progress.component.scss'],
})
export class ProfileProgressComponent implements OnInit {
  progressList: LearningProgress[] = [];
  isLoading = true;
  constructor(private profileService: ProfileService) {}
  ngOnInit(): void {
    this.profileService.getProgress().subscribe({
      next: (p) => { this.progressList = p; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }
}
