import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-page-header',
  standalone: false,
  template: `
    <header class="page-header">
      <div class="page-header__container">
        <h1 class="page-header__title">{{ title }}</h1>
        <p class="page-header__subtitle" *ngIf="subtitle">{{ subtitle }}</p>
        <ng-content></ng-content>
      </div>
    </header>
  `,
  styles: [`
    @use '../../../shared/styles/variables' as *;
    .page-header {
      background: #ffffff;
      border-bottom: 1px solid #E2E8F0;
      padding: 2rem 0;
      margin-bottom: 2rem;

      &__container {
        max-width: 1200px;
        margin: 0 auto;
        padding: 0 1rem;
      }

      &__title {
        font-size: 1.875rem;
        font-weight: 700;
        color: #0F172A;
        margin: 0 0 0.5rem;
      }

      &__subtitle {
        font-size: 1rem;
        color: #64748B;
        margin: 0;
      }
    }
  `],
})
export class PageHeaderComponent {
  @Input() title = '';
  @Input() subtitle = '';
}
