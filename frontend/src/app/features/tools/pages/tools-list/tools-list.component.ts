import { Component, OnInit } from '@angular/core';
import { ToolsService, Tool } from '../../../../core/services/tools.service';
import { SeoService } from '../../../../core/services/seo.service';

@Component({
  selector: 'app-tools-list',
  standalone: false,
  templateUrl: './tools-list.component.html',
  styleUrls: ['./tools-list.component.scss'],
})
export class ToolsListComponent implements OnInit {
  tools: Tool[] = [];
  isLoading = true;

  constructor(private toolsService: ToolsService, private seo: SeoService) {}

  ngOnInit(): void {
    this.seo.setPageMeta({ title: 'Browser Tools', description: 'Free browser-based tools on Creolive Digital' });
    this.toolsService.getTools().subscribe({
      next: (tools) => { this.tools = tools; this.isLoading = false; },
      error: () => { this.isLoading = false; },
    });
  }
}
