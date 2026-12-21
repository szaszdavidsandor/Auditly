import { provideHttpClient, withFetch } from '@angular/common/http';
import { ApplicationConfig, isDevMode, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { ApiAuthService } from './login/services/api-auth.service';
import { AuthService } from './login/services/auth.service';
import { MockAuthService } from './login/services/mock-auth.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding()),
    provideHttpClient(withFetch()),
    { provide: AuthService, useClass: isDevMode() ? MockAuthService : ApiAuthService },
  ],
};
