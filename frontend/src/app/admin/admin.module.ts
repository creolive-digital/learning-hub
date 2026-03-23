import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../shared/shared.module';
import { AdminComponent } from './admin.component';
import { AdminDashboardComponent } from './pages/dashboard/admin-dashboard.component';
import { AdminUsersComponent } from './pages/users/admin-users.component';
import { AdminCommentsComponent } from './pages/comments/admin-comments.component';
import { AdminTopicsComponent } from './pages/topics/admin-topics.component';
import { AdminLessonsComponent } from './pages/lessons/admin-lessons.component';
import { AdminBlogComponent } from './pages/blog/admin-blog.component';
import { AdminToolsComponent } from './pages/tools/admin-tools.component';
import { AdminSubscriptionsComponent } from './pages/subscriptions/admin-subscriptions.component';
import { AdminContributorsComponent } from './pages/contributors/admin-contributors.component';
import { AdminGuard } from '../core/guards/auth.guard';

const routes: Routes = [
  {
    path: '',
    component: AdminComponent,
    canActivate: [AdminGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: AdminDashboardComponent },
      { path: 'topics', component: AdminTopicsComponent },
      { path: 'lessons', component: AdminLessonsComponent },
      { path: 'blog', component: AdminBlogComponent },
      { path: 'tools', component: AdminToolsComponent },
      { path: 'users', component: AdminUsersComponent },
      { path: 'comments', component: AdminCommentsComponent },
      { path: 'subscriptions', component: AdminSubscriptionsComponent },
      { path: 'contributors', component: AdminContributorsComponent },
    ],
  },
];

@NgModule({
  declarations: [
    AdminComponent,
    AdminDashboardComponent,
    AdminUsersComponent,
    AdminCommentsComponent,
    AdminTopicsComponent,
    AdminLessonsComponent,
    AdminBlogComponent,
    AdminToolsComponent,
    AdminSubscriptionsComponent,
    AdminContributorsComponent,
  ],
  imports: [SharedModule, RouterModule.forChild(routes)],
})
export class AdminModule {}
