import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { LearnService } from '../../../../core/services/learn.service';
import { SeoService } from '../../../../core/services/seo.service';
import { TopicDetail } from '../../../../core/models/learn.models';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-topic-detail',
  standalone: false,
  templateUrl: './topic-detail.component.html',
  styleUrls: ['./topic-detail.component.scss'],
})
export class TopicDetailComponent implements OnInit {
  topic: TopicDetail | null = null;
  isLoading = true;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private learnService: LearnService,
    private seo: SeoService,
    private translate: TranslateService
  ) {}

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug')!;
    this.learnService.getTopicBySlug(slug).subscribe({
      next: (topic) => {
        this.topic = topic;
        this.isLoading = false;
        this.seo.setPageMeta({
          title: this.getTitle(),
          description: topic.description,
          image: topic.coverImageUrl,
        });
      },
      error: () => { this.error = 'Topic not found.'; this.isLoading = false; },
    });
  }

  get currentLang(): string { return this.translate.currentLang; }

  getTitle(): string {
    return this.currentLang === 'si' && this.topic?.titleSi ? this.topic.titleSi : this.topic?.title ?? '';
  }

  getLessonTitle(lesson: { title: string; titleSi: string }): string {
    return this.currentLang === 'si' && lesson.titleSi ? lesson.titleSi : lesson.title;
  }
}
