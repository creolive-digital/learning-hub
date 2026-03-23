import { Component, OnInit } from '@angular/core';
import { ProfileService } from '../../../../core/services/profile.service';

@Component({
  selector: 'app-reading-history',
  standalone: false,
  templateUrl: './reading-history.component.html',
  styleUrls: ['./reading-history.component.scss'],
})
export class ReadingHistoryComponent implements OnInit {
  history: any[] = [];
  isLoading = true;
  constructor(private profileService: ProfileService) {}
  ngOnInit(): void {
    this.profileService.getReadingHistory().subscribe({
      next: (h) => { this.history = h; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }
}
