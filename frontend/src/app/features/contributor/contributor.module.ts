import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { ContributorApplyComponent } from './pages/apply/contributor-apply.component';
import { ContributorDashboardComponent } from './pages/dashboard/contributor-dashboard.component';
import { AuthGuard, ContributorGuard } from '../../core/guards/auth.guard';

const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'apply', component: ContributorApplyComponent, canActivate: [AuthGuard] },
  { path: 'dashboard', component: ContributorDashboardComponent, canActivate: [ContributorGuard] },
];

@NgModule({
  declarations: [ContributorApplyComponent, ContributorDashboardComponent],
  imports: [SharedModule, RouterModule.forChild(routes)],
})
export class ContributorModule {}
