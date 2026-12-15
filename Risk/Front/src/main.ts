import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { applyStoredTheme } from './app/core/theme/theme.service';

applyStoredTheme();
bootstrapApplication(App, appConfig).catch(error => console.error(error));
