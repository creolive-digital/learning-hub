import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-loading-spinner',
  standalone: false,
  template: `
    <div class="spinner-wrap" [class.spinner-wrap--overlay]="overlay" role="status" aria-live="polite">
      <mat-progress-spinner
        mode="indeterminate"
        [diameter]="diameter"
        color="primary">
      </mat-progress-spinner>
      <span class="sr-only">{{ 'actions.loading' | translate }}</span>
    </div>
  `,
  styles: [`
    .spinner-wrap {
      display: flex;
      align-items: center;
      justify-content: center;
      padding: 2rem;

      &--overlay {
        position: fixed;
        inset: 0;
        background: rgba(255,255,255,0.8);
        z-index: 400;
      }
    }
  `],
})
export class LoadingSpinnerComponent {
  @Input() diameter = 40;
  @Input() overlay = false;
}
