import { Injectable } from '@angular/core';
import { Title, Meta } from '@angular/platform-browser';

@Injectable({ providedIn: 'root' })
export class SeoService {
  constructor(private title: Title, private meta: Meta) {}

  setPageMeta(options: {
    title?: string;
    description?: string;
    image?: string;
    url?: string;
    type?: string;
  }): void {
    const siteName = 'Creolive Digital';
    const fullTitle = options.title ? `${options.title} | ${siteName}` : siteName;

    this.title.setTitle(fullTitle);

    if (options.description) {
      this.meta.updateTag({ name: 'description', content: options.description });
      this.meta.updateTag({ property: 'og:description', content: options.description });
      this.meta.updateTag({ name: 'twitter:description', content: options.description });
    }

    this.meta.updateTag({ property: 'og:title', content: fullTitle });
    this.meta.updateTag({ name: 'twitter:title', content: fullTitle });

    if (options.image) {
      this.meta.updateTag({ property: 'og:image', content: options.image });
      this.meta.updateTag({ name: 'twitter:image', content: options.image });
    }

    if (options.url) {
      this.meta.updateTag({ property: 'og:url', content: options.url });
    }

    this.meta.updateTag({ property: 'og:type', content: options.type ?? 'website' });
    this.meta.updateTag({ property: 'og:site_name', content: siteName });
  }
}
