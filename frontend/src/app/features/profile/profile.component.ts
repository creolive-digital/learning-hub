import { Component } from '@angular/core';

interface NavItem { label: string; path: string; icon: string; }

@Component({
  selector: 'app-profile',
  standalone: false,
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss'],
})
export class ProfileComponent {
  navItems: NavItem[] = [
    { label: 'Dashboard', path: 'dashboard', icon: 'dashboard' },
    { label: 'Progress', path: 'progress', icon: 'trending_up' },
    { label: 'Reading History', path: 'reading-history', icon: 'history' },
    { label: 'Subscription', path: 'subscription', icon: 'star' },
    { label: 'Settings', path: 'settings', icon: 'settings' },
  ];
}
