import { Component, OnInit } from '@angular/core';
import { AdminService } from '../../../core/services/admin.service';
@Component({ selector: 'app-admin-blog', standalone: false, templateUrl: './admin-blog.component.html', styleUrls: ['./admin-blog.component.scss'] })
export class AdminBlogComponent implements OnInit {
  items: any[] = [];
  isLoading = true;
  constructor(private adminService: AdminService) {}
  ngOnInit(): void {
    this.adminService.getBlogPosts().subscribe({ next: (d: any) => { this.items = Array.isArray(d) ? d : d.posts || []; this.isLoading = false; }, error: () => { this.isLoading = false; } });
  }
}
