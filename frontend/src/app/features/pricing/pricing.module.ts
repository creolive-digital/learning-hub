import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { PricingPageComponent } from './pages/pricing/pricing-page.component';

const routes: Routes = [
  { path: '', component: PricingPageComponent },
];

@NgModule({
  declarations: [PricingPageComponent],
  imports: [SharedModule, RouterModule.forChild(routes)],
})
export class PricingModule {}
