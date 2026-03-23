import { Component, OnInit } from '@angular/core';
import { AdminService } from '../../../core/services/admin.service';
@Component({ selector: 'app-admin-topics', standalone: false, templateUrl: './admin-topics.component.html', styleUrls: ['./admin-topics.component.scss'] })
export class AdminTopicsComponent implements OnInit {
  items: any[] = [];
  isLoading = true;
  constructor(private adminService: AdminService) {}
  ngOnInit(): void {
    this.adminService.getTopics().subscribe({ next: (d: any) => { this.items = Array.isArray(d) ? d : d.posts || []; this.isLoading = false; }, error: () => { this.isLoading = false; } });
  }
}
