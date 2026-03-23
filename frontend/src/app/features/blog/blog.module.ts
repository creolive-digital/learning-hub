import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { BlogComponent } from './blog.component';
import { BlogListComponent } from './pages/blog-list/blog-list.component';
import { BlogPostComponent } from './pages/blog-post/blog-post.component';

const routes: Routes = [
  {
    path: '',
    component: BlogComponent,
    children: [
      { path: '', component: BlogListComponent },
      { path: ':slug', component: BlogPostComponent },
    ],
  },
];

@NgModule({
  declarations: [BlogComponent, BlogListComponent, BlogPostComponent],
  imports: [SharedModule, RouterModule.forChild(routes)],
})
export class BlogModule {}
