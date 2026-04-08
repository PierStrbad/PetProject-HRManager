import { ApplicationConfig } from '@angular/core';
import { provideRouter, Router } from '@angular/router';

import { routes } from './app.routes';
import { provideClientHydration } from '@angular/platform-browser';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideHttpClient, withFetch, withInterceptors } from '@angular/common/http';
import { tokenInterceptor } from './interceptors/token.interceptor';
import { NoitificationService } from './services/notification/noitification.service';
import { CandidateService } from './services/candidate/candidate.service';
import { InterviewService } from './services/interview/interview.service';
import { AccountService } from './services/account/account.service';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideClientHydration(),
    provideAnimationsAsync(),
    provideHttpClient(
      withFetch(),
      withInterceptors([tokenInterceptor])
    ),
    Router,
    CandidateService,
    InterviewService,
    NoitificationService,
    AccountService
  ]
};