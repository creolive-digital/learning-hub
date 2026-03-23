import { Component } from '@angular/core';

@Component({
  selector: 'app-home',
  standalone: false,
  template: `
    <div class="home-placeholder">
      <h1>{{ 'home.title' | translate }}</h1>
      <p>{{ 'home.subtitle' | translate }}</p>
    </div>
  `,
  styles: [`
    .home-placeholder {
      padding: 2rem;
      text-align: center;
    }
  `],
})
export class HomeComponent {}
