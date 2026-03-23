import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { LearnService } from '../../../../core/services/learn.service';
import { SeoService } from '../../../../core/services/seo.service';
import { AuthService } from '../../../../core/services/auth.service';
import { LessonDetail } from '../../../../core/models/learn.models';
import { TranslateService } from '@ngx-translate/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-lesson-detail',
  standalone: false,
  templateUrl: './lesson-detail.component.html',
  styleUrls: ['./lesson-detail.component.scss'],
})
export class LessonDetailComponent implements OnInit {
  lesson: LessonDetail | null = null;
  isPremiumGated = false;
  isLoading = true;
  error = '';
  isMarkingComplete = false;

  constructor(
    private route: ActivatedRoute,
    private learnService: LearnService,
    private seo: SeoService,
    private auth: AuthService,
    private sanitizer: DomSanitizer,
    private translate: TranslateService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('lessonSlug') ?? this.route.snapshot.paramMap.get('slug')!;
    this.learnService.getLessonBySlug(slug).subscribe({
      next: ({ lesson, isPremiumGated }) => {
        this.lesson = lesson;
        this.isPremiumGated = isPremiumGated;
        this.isLoading = false;
        this.seo.setPageMeta({
          title: this.getTitle(),
          description: lesson.summary ?? lesson.title,
          type: 'article',
        });
      },
      error: () => { this.error = 'Lesson not found.'; this.isLoading = false; },
    });
  }

  get currentLang(): string { return this.translate.currentLang; }
  get isLoggedIn(): boolean { return this.auth.isLoggedIn; }
  get isPremium(): boolean { return this.auth.isPremium; }

  getTitle(): string {
    return this.currentLang === 'si' && this.lesson?.titleSi ? this.lesson.titleSi : this.lesson?.title ?? '';
  }

  getContent(): SafeHtml {
    if (!this.lesson) return '';
    const content = this.currentLang === 'si' && this.lesson.contentSi
      ? this.lesson.contentSi
      : this.lesson.content;
    return this.sanitizer.bypassSecurityTrustHtml(content);
  }

  markComplete(): void {
    if (!this.lesson || !this.isLoggedIn) return;
    this.isMarkingComplete = true;
    this.learnService.trackProgress(this.lesson.id, !this.lesson.isCompleted).subscribe({
      next: () => {
        this.lesson!.isCompleted = !this.lesson!.isCompleted;
        this.isMarkingComplete = false;
        this.snackBar.open(this.lesson!.isCompleted ? 'Lesson marked as complete!' : 'Marked as incomplete', 'Close', { duration: 3000 });
      },
      error: () => { this.isMarkingComplete = false; },
    });
  }
}
