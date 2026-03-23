import { Component, Input } from '@angular/core';

type BadgeVariant = 'premium' | 'free' | 'new' | 'en' | 'si' | 'success' | 'warning' | 'danger' | 'info';

@Component({
  selector: 'app-badge',
  standalone: false,
  template: `<span class="badge badge--{{ variant }}">{{ label }}</span>`,
  styles: [`
    .badge {
      display: inline-flex;
      align-items: center;
      border-radius: 9999px;
      padding: 2px 10px;
      font-size: 0.69rem;
      font-weight: 700;
      letter-spacing: 0.04em;
      text-transform: uppercase;
      white-space: nowrap;

      &--premium  { background: #E4F5CC; color: #547A22; border: 1px solid #CAEB9B; }
      &--free     { background: #EEF2FF; color: #1F3FA0; border: 1px solid #B3C4FF; }
      &--new      { background: #FFF0F0; color: #C21020; border: 1px solid #FFB0B0; }
      &--en       { background: #EEF2FF; color: #1F3FA0; border: 1px solid #B3C4FF; }
      &--si       { background: #E4F5CC; color: #547A22; border: 1px solid #CAEB9B; }
      &--success  { background: #F0FDF4; color: #15803D; border: 1px solid #BBF7D0; }
      &--warning  { background: #FFFBEB; color: #B45309; border: 1px solid #FDE68A; }
      &--danger   { background: #FFF0F0; color: #C21020; border: 1px solid #FFB0B0; }
      &--info     { background: #EEF2FF; color: #1F3FA0; border: 1px solid #B3C4FF; }
    }
  `],
})
export class BadgeComponent {
  @Input() variant: BadgeVariant = 'info';
  @Input() label = '';
}
