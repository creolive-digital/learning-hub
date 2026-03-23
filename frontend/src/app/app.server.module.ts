import { NgModule } from '@angular/core';
import { ServerModule } from '@angular/platform-server';
import { AppModule } from './app.module';
import { AppComponent } from './app.component';

/**
 * Angular Universal (SSR) server-side module.
 * To enable SSR, run: ng add @angular/ssr
 * This module bootstraps the app on the server for pre-rendering.
 */
@NgModule({
  imports: [
    AppModule,
    ServerModule,
  ],
  bootstrap: [AppComponent],
})
export class AppServerModule {}
