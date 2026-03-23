import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ReactiveFormsModule } from '@angular/forms';
import { TranslateModule } from '@ngx-translate/core';

// Angular Material
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatChipsModule } from '@angular/material/chips';
import { MatBadgeModule } from '@angular/material/badge';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatDialogModule } from '@angular/material/dialog';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTabsModule } from '@angular/material/tabs';

// Shared Components
import { NavbarComponent } from './components/navbar/navbar.component';
import { FooterComponent } from './components/footer/footer.component';
import { LoadingSpinnerComponent } from './components/loading-spinner/loading-spinner.component';
import { EmptyStateComponent } from './components/empty-state/empty-state.component';
import { BadgeComponent } from './components/badge/badge.component';
import { PageHeaderComponent } from './components/page-header/page-header.component';
import { SkeletonCardComponent } from './components/skeleton-card/skeleton-card.component';
import { CommentsComponent } from './components/comments/comments.component';

const MATERIAL_MODULES = [
  MatButtonModule, MatCardModule, MatInputModule, MatFormFieldModule,
  MatIconModule, MatProgressSpinnerModule, MatSnackBarModule,
  MatChipsModule, MatBadgeModule, MatMenuModule, MatDividerModule,
  MatTooltipModule, MatProgressBarModule, MatTableModule,
  MatPaginatorModule, MatDialogModule, MatSelectModule,
  MatCheckboxModule, MatTabsModule,
];

const SHARED_COMPONENTS = [
  NavbarComponent, FooterComponent, LoadingSpinnerComponent,
  EmptyStateComponent, BadgeComponent, PageHeaderComponent,
  SkeletonCardComponent, CommentsComponent,
];

@NgModule({
  declarations: [...SHARED_COMPONENTS],
  imports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    TranslateModule,
    ...MATERIAL_MODULES,
  ],
  exports: [
    CommonModule,
    RouterModule,
    ReactiveFormsModule,
    TranslateModule,
    ...MATERIAL_MODULES,
    ...SHARED_COMPONENTS,
  ],
})
export class SharedModule {}
