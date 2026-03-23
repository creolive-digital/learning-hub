import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { ToolsService, ToolDetail } from '../../../../core/services/tools.service';
import { SeoService } from '../../../../core/services/seo.service';

@Component({
  selector: 'app-tool-detail',
  standalone: false,
  templateUrl: './tool-detail.component.html',
  styleUrls: ['./tool-detail.component.scss'],
})
export class ToolDetailComponent implements OnInit {
  tool: ToolDetail | null = null;
  isLoading = true;
  error = '';

  constructor(
    private route: ActivatedRoute,
    private toolsService: ToolsService,
    private seo: SeoService,
    private sanitizer: DomSanitizer
  ) {}

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug')!;
    this.toolsService.getTool(slug).subscribe({
      next: (tool) => {
        this.tool = tool;
        this.isLoading = false;
        this.seo.setPageMeta({ title: tool.name, description: tool.description });
      },
      error: () => { this.error = 'Tool not found.'; this.isLoading = false; },
    });
  }

  getSafeHtml(): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(this.tool?.htmlContent ?? '');
  }

  // Determine which built-in tool to show based on slug
  get toolType(): string | null {
    const slug = this.tool?.slug ?? '';
    if (slug.includes('text-replacer')) return 'text-replacer';
    if (slug.includes('image-resizer')) return 'image-resizer';
    if (slug.includes('mind-relax') || slug.includes('relaxing')) return 'mind-relaxing';
    return null;
  }
}
