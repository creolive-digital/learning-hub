import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

const routes: Routes = [
  {
    path: '',
    loadChildren: () =>
      import('./features/home/home.module').then(m => m.HomeModule),
  },
  {
    path: 'learn',
    loadChildren: () =>
      import('./features/learn/learn.module').then(m => m.LearnModule),
  },
  {
    path: 'blog',
    loadChildren: () =>
      import('./features/blog/blog.module').then(m => m.BlogModule),
  },
  {
    path: 'tools',
    loadChildren: () =>
      import('./features/tools/tools.module').then(m => m.ToolsModule),
  },
  {
    path: 'auth',
    loadChildren: () =>
      import('./features/auth/auth.module').then(m => m.AuthModule),
  },
  {
    path: 'profile',
    loadChildren: () =>
      import('./features/profile/profile.module').then(m => m.ProfileModule),
  },
  {
    path: 'pricing',
    loadChildren: () =>
      import('./features/pricing/pricing.module').then(m => m.PricingModule),
  },
  {
    path: 'contributor',
    loadChildren: () =>
      import('./features/contributor/contributor.module').then(m => m.ContributorModule),
  },
  {
    path: 'admin',
    loadChildren: () =>
      import('./admin/admin.module').then(m => m.AdminModule),
  },
  {
    path: '**',
    redirectTo: '',
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes, {
    scrollPositionRestoration: 'enabled',
    anchorScrolling: 'enabled',
  })],
  exports: [RouterModule],
})
export class AppRoutingModule {}
