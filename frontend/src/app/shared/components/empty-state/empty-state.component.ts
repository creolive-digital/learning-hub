import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-empty-state',
  standalone: false,
  template: `
    <div class="empty-state" role="status">
      <mat-icon class="empty-state__icon">{{ icon }}</mat-icon>
      <h3 class="empty-state__title">{{ title }}</h3>
      <p class="empty-state__message">{{ message }}</p>
      <ng-content></ng-content>
    </div>
  `,
  styles: [`
    @use '../../../shared/styles/variables' as *;
    .empty-state {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 4rem 2rem;
      text-align: center;
      gap: 1rem;

      &__icon {
        font-size: 3rem;
        width: 3rem;
        height: 3rem;
        color: #94A3B8;
      }

      &__title {
        font-size: 1.125rem;
        font-weight: 600;
        color: #334155;
        margin: 0;
      }

      &__message {
        font-size: 0.875rem;
        color: #64748B;
        margin: 0;
        max-width: 360px;
      }
    }
  `],
})
export class EmptyStateComponent {
  @Input() icon = 'inbox';
  @Input() title = 'Nothing here yet';
  @Input() message = '';
}
