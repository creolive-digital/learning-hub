import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { LearnComponent } from './learn.component';
import { TopicsListComponent } from './pages/topics-list/topics-list.component';
import { TopicDetailComponent } from './pages/topic-detail/topic-detail.component';
import { LessonDetailComponent } from './pages/lesson-detail/lesson-detail.component';

const routes: Routes = [
  {
    path: '',
    component: LearnComponent,
    children: [
      { path: '', component: TopicsListComponent },
      { path: ':slug', component: TopicDetailComponent },
      { path: ':slug/:lessonSlug', component: LessonDetailComponent },
    ],
  },
];

@NgModule({
  declarations: [
    LearnComponent,
    TopicsListComponent,
    TopicDetailComponent,
    LessonDetailComponent,
  ],
  imports: [SharedModule, RouterModule.forChild(routes)],
})
export class LearnModule {}
