import { Component, OnInit } from '@angular/core';
import { LearnService } from '../../../../core/services/learn.service';
import { SeoService } from '../../../../core/services/seo.service';
import { Topic } from '../../../../core/models/learn.models';
import { TranslateService } from '@ngx-translate/core';

@Component({
  selector: 'app-topics-list',
  standalone: false,
  templateUrl: './topics-list.component.html',
  styleUrls: ['./topics-list.component.scss'],
})
export class TopicsListComponent implements OnInit {
  topics: Topic[] = [];
  isLoading = true;
  error = '';
  selectedLanguage = '';

  constructor(
    private learnService: LearnService,
    private seo: SeoService,
    private translate: TranslateService
  ) {}

  ngOnInit(): void {
    this.seo.setPageMeta({
      title: 'Learn',
      description: 'Browse all learning topics on Creolive Digital',
    });
    this.loadTopics();
  }

  loadTopics(): void {
    this.isLoading = true;
    this.learnService.getTopics(this.selectedLanguage || undefined).subscribe({
      next: (topics) => { this.topics = topics; this.isLoading = false; },
      error: () => { this.error = 'Failed to load topics.'; this.isLoading = false; },
    });
  }

  get currentLang(): string {
    return this.translate.currentLang;
  }

  getTitle(topic: Topic): string {
    return this.currentLang === 'si' && topic.titleSi ? topic.titleSi : topic.title;
  }

  getDescription(topic: Topic): string {
    return this.currentLang === 'si' && topic.descriptionSi ? topic.descriptionSi : topic.description;
  }
}
