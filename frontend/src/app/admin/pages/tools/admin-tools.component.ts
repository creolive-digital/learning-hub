import { Component, OnInit } from '@angular/core';
import { AdminService } from '../../../core/services/admin.service';
@Component({ selector: 'app-admin-tools', standalone: false, templateUrl: './admin-tools.component.html', styleUrls: ['./admin-tools.component.scss'] })
export class AdminToolsComponent implements OnInit {
  items: any[] = [];
  isLoading = true;
  constructor(private adminService: AdminService) {}
  ngOnInit(): void {
    this.adminService.getTools().subscribe({ next: (d: any) => { this.items = Array.isArray(d) ? d : d.posts || []; this.isLoading = false; }, error: () => { this.isLoading = false; } });
  }
}
