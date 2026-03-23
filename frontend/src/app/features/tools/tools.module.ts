import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from '../../shared/shared.module';
import { FormsModule } from '@angular/forms';
import { ToolsComponent } from './tools.component';
import { ToolsListComponent } from './pages/tools-list/tools-list.component';
import { ToolDetailComponent } from './pages/tool-detail/tool-detail.component';
import { TextReplacerComponent } from './components/text-replacer/text-replacer.component';
import { ImageResizerComponent } from './components/image-resizer/image-resizer.component';
import { MindRelaxingComponent } from './components/mind-relaxing/mind-relaxing.component';

const routes: Routes = [
  {
    path: '',
    component: ToolsComponent,
    children: [
      { path: '', component: ToolsListComponent },
      { path: ':slug', component: ToolDetailComponent },
    ],
  },
];

@NgModule({
  declarations: [
    ToolsComponent,
    ToolsListComponent,
    ToolDetailComponent,
    TextReplacerComponent,
    ImageResizerComponent,
    MindRelaxingComponent,
  ],
  imports: [SharedModule, FormsModule, RouterModule.forChild(routes)],
})
export class ToolsModule {}
