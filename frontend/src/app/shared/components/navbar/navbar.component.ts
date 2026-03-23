import { Component, OnInit, OnDestroy } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { Subscription } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: false,
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss'],
})
export class NavbarComponent implements OnInit, OnDestroy {
  currentLang = 'en';
  isMenuOpen = false;
  isLoggedIn = false;
  private sub?: Subscription;

  constructor(
    private translate: TranslateService,
    public authService: AuthService
  ) {}

  ngOnInit(): void {
    // Restore language from localStorage first
    const saved = localStorage.getItem('creolive_lang') as 'en' | 'si' | null;
    if (saved && ['en', 'si'].includes(saved)) {
      this.currentLang = saved;
      this.translate.use(saved);
      document.documentElement.lang = saved;
    } else {
      this.currentLang = this.translate.currentLang ?? 'en';
    }

    // Track login state
    this.sub = this.authService.currentUser$.subscribe(user => {
      this.isLoggedIn = !!user;
      // Sync language with user's profile preference
      if (user?.preferredLanguage && user.preferredLanguage !== this.currentLang) {
        const lang = user.preferredLanguage.toLowerCase() as 'en' | 'si';
        if (['en', 'si'].includes(lang)) {
          this.currentLang = lang;
          this.translate.use(lang);
          document.documentElement.lang = lang;
        }
      }
    });
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  switchLanguage(lang: 'en' | 'si'): void {
    this.currentLang = lang;
    this.translate.use(lang);
    localStorage.setItem('creolive_lang', lang);
    document.documentElement.lang = lang;
  }

  toggleMenu(): void {
    this.isMenuOpen = !this.isMenuOpen;
  }

  logout(): void {
    this.authService.logout().subscribe({ error: () => {} });
    this.isMenuOpen = false;
  }

  get userDisplayName(): string {
    return this.authService.currentUser?.fullName || this.authService.currentUser?.email || 'User';
  }
}
