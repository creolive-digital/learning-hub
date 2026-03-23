import { Component } from '@angular/core';

@Component({
  selector: 'app-admin',
  standalone: false,
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.scss'],
})
export class AdminComponent {
  navItems = [
    { label: 'Dashboard', path: 'dashboard', icon: 'dashboard' },
    { label: 'Topics', path: 'topics', icon: 'school' },
    { label: 'Lessons', path: 'lessons', icon: 'play_circle_outline' },
    { label: 'Blog Posts', path: 'blog', icon: 'article' },
    { label: 'Tools', path: 'tools', icon: 'build' },
    { label: 'Users', path: 'users', icon: 'people' },
    { label: 'Comments', path: 'comments', icon: 'chat_bubble_outline' },
    { label: 'Subscriptions', path: 'subscriptions', icon: 'subscriptions' },
    { label: 'Contributors', path: 'contributors', icon: 'group_add' },
  ];
}
