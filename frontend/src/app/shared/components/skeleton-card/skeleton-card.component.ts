import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-skeleton-card',
  standalone: false,
  template: `
    <div class="skeleton-card" [attr.aria-busy]="true" aria-label="Loading...">
      <div class="skeleton skeleton--image" *ngIf="showImage"></div>
      <div class="skeleton-card__body">
        <div class="skeleton skeleton--title"></div>
        <div class="skeleton skeleton--text"></div>
        <div class="skeleton skeleton--text skeleton--short"></div>
      </div>
    </div>
  `,
  styles: [`
    .skeleton-card {
      background: #fff;
      border: 1px solid #E2E8F0;
      border-radius: 12px;
      overflow: hidden;

      &__body { padding: 1.5rem; display: flex; flex-direction: column; gap: 0.75rem; }
    }

    .skeleton {
      background: linear-gradient(90deg, #F1F4F8 25%, #E2E8F0 50%, #F1F4F8 75%);
      background-size: 200% 100%;
      animation: shimmer 1.5s infinite;
      border-radius: 4px;

      &--image  { height: 180px; border-radius: 0; }
      &--title  { height: 1.25rem; width: 70%; }
      &--text   { height: 0.875rem; width: 100%; }
      &--short  { width: 50%; }
    }

    @keyframes shimmer {
      0%   { background-position: 200% 0; }
      100% { background-position: -200% 0; }
    }
  `],
})
export class SkeletonCardComponent {
  @Input() showImage = true;
}
