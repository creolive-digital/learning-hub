import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { BlogService } from '../../../../core/services/blog.service';
import { SeoService } from '../../../../core/services/seo.service';
import { AuthService } from '../../../../core/services/auth.service';
import { BlogPostDetail } from '../../../../core/models/blog.models';

@Component({
  selector: 'app-blog-post',
  standalone: false,
  templateUrl: './blog-post.component.html',
  styleUrls: ['./blog-post.component.scss'],
})
export class BlogPostComponent implements OnInit {
  post: BlogPostDetail | null = null;
  isLoading = true;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private blogService: BlogService,
    private seo: SeoService,
    private auth: AuthService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug')!;
    this.blogService.getPost(slug).subscribe({
      next: (post) => {
        this.post = post;
        this.isLoading = false;
        this.seo.setPageMeta({
          title: post.title,
          description: post.excerpt ?? post.title,
          image: post.coverImageUrl,
          type: 'article',
        });
        // Mark as read if logged in
        if (this.auth.isLoggedIn && !post.isRead) {
          this.blogService.markRead(post.id).subscribe();
        }
      },
      error: () => { this.error = 'Post not found.'; this.isLoading = false; },
    });
  }

  getContent(): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(this.post?.content ?? '');
  }
}
