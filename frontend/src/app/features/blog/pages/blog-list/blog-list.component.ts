import { Component, OnInit } from '@angular/core';
import { BlogService } from '../../../../core/services/blog.service';
import { SeoService } from '../../../../core/services/seo.service';
import { AuthService } from '../../../../core/services/auth.service';
import { BlogPostSummary, BlogCategory } from '../../../../core/models/blog.models';

@Component({
  selector: 'app-blog-list',
  standalone: false,
  templateUrl: './blog-list.component.html',
  styleUrls: ['./blog-list.component.scss'],
})
export class BlogListComponent implements OnInit {
  posts: BlogPostSummary[] = [];
  categories: BlogCategory[] = [];
  isLoading = true;
  selectedCategory = '';
  selectedLanguage = '';
  currentPage = 1;
  totalPosts = 0;
  pageSize = 12;

  constructor(
    private blogService: BlogService,
    private seo: SeoService,
    private auth: AuthService
  ) {}

  ngOnInit(): void {
    this.seo.setPageMeta({ title: 'Blog', description: 'Read articles on Creolive Digital' });
    this.loadCategories();
    this.loadPosts();
  }

  loadPosts(): void {
    this.isLoading = true;
    this.blogService.getPosts({
      page: this.currentPage,
      pageSize: this.pageSize,
      category: this.selectedCategory || undefined,
      language: this.selectedLanguage || undefined,
    }).subscribe({
      next: (res) => {
        this.posts = res.posts;
        this.totalPosts = res.total;
        this.isLoading = false;
      },
      error: () => { this.isLoading = false; },
    });
  }

  loadCategories(): void {
    this.blogService.getCategories().subscribe({ next: (cats) => { this.categories = cats; } });
  }

  markRead(post: BlogPostSummary): void {
    if (!this.auth.isLoggedIn || post.isRead) return;
    this.blogService.markRead(post.id).subscribe({ next: () => { post.isRead = true; } });
  }

  onCategoryChange(category: string): void {
    this.selectedCategory = category;
    this.currentPage = 1;
    this.loadPosts();
  }

  onLanguageChange(language: string): void {
    this.selectedLanguage = language;
    this.currentPage = 1;
    this.loadPosts();
  }

  get totalPages(): number { return Math.ceil(this.totalPosts / this.pageSize); }
}
