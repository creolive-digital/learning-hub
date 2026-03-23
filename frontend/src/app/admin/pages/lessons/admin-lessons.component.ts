import { Component, OnInit } from '@angular/core';
import { AdminService } from '../../../core/services/admin.service';
@Component({ selector: 'app-admin-lessons', standalone: false, templateUrl: './admin-lessons.component.html', styleUrls: ['./admin-lessons.component.scss'] })
export class AdminLessonsComponent implements OnInit {
  items: any[] = [];
  isLoading = true;
  constructor(private adminService: AdminService) {}
  ngOnInit(): void {
    this.adminService.getLessons().subscribe({ next: (d: any) => { this.items = Array.isArray(d) ? d : d.posts || []; this.isLoading = false; }, error: () => { this.isLoading = false; } });
  }
}
