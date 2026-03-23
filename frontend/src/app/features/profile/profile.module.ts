import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { ProfileComponent } from './profile.component';
import { ProfileDashboardComponent } from './pages/dashboard/dashboard.component';
import { ProfileProgressComponent } from './pages/progress/progress.component';
import { ReadingHistoryComponent } from './pages/reading-history/reading-history.component';
import { ProfileSettingsComponent } from './pages/settings/settings.component';
import { ProfileSubscriptionComponent } from './pages/subscription/subscription.component';
import { AuthGuard } from '../../core/guards/auth.guard';

const routes: Routes = [
  {
    path: '',
    component: ProfileComponent,
    canActivate: [AuthGuard],
    children: [
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'dashboard', component: ProfileDashboardComponent },
      { path: 'progress', component: ProfileProgressComponent },
      { path: 'reading-history', component: ReadingHistoryComponent },
      { path: 'settings', component: ProfileSettingsComponent },
      { path: 'subscription', component: ProfileSubscriptionComponent },
    ],
  },
];

@NgModule({
  declarations: [
    ProfileComponent,
    ProfileDashboardComponent,
    ProfileProgressComponent,
    ReadingHistoryComponent,
    ProfileSettingsComponent,
    ProfileSubscriptionComponent,
  ],
  imports: [SharedModule, RouterModule.forChild(routes)],
})
export class ProfileModule {}
