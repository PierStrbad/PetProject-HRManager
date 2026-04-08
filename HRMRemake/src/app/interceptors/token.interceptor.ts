import { inject } from '@angular/core';
import { HttpErrorResponse, HttpHandlerFn, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { catchError, switchMap, throwError } from 'rxjs';
import { NoitificationService } from '../services/notification/noitification.service';
import { Router } from '@angular/router';
import { AccountService } from '../services/account/account.service';
import { ErrorHandlerService } from '../error-handling/error-handler.service';
import { LocalStorageService } from '../services/storageServices/local/local-storage.service';

export const tokenInterceptor: HttpInterceptorFn = (req, next) => {

  const notifiServ = inject(NoitificationService);
  const router = inject(Router);
  const accountServ = inject(AccountService);
  const errorHandler = inject(ErrorHandlerService);
  const localStorageServ = inject(LocalStorageService);

  const token = accountServ.getAccountToken();
  if (token.length === 0) {
    return next(req).pipe(
      catchError((err: HttpErrorResponse) => {
        if (err.status === 404 || err.status === 400 || err.status === 500) {
          return throwError(() => errorHandler.handleError(req, next, err));
        }
        return throwError(() => { 
          new Error('Authentication token is empty');
          router.navigateByUrl('');
          notifiServ.openSnackbar("We ran into a problem, please try to login again");
          localStorageServ.clear();
        });
      })
    );
  }

  const clonedRequest = req.clone({
    setHeaders: token ? { Authorization: `Bearer ${token}` } : {}
  });

  return next(clonedRequest).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status === 401) {
        return handleUnAuthorizedError(req, next, accountServ, notifiServ, router);
      }
      return throwError(() => errorHandler.handleError(req, next, err));
    })
  );
}

function handleUnAuthorizedError(req: HttpRequest<any>, next: HttpHandlerFn, accountServ: AccountService, notifiServ: NoitificationService, router: Router){
  return accountServ.refreshToken().pipe(
    switchMap((data: any) => {
      accountServ.storeNewTokens(data.TokenData);
      req = req.clone({
        setHeaders: {Authorization:`Bearer ${data.TokenData.Token}`}
      });
      return next(req);
    }),
    catchError((err) => {
      return throwError(() => {
        accountServ.logout();
        notifiServ.openSnackbar("Token has expired. Please login again.");
        router.navigateByUrl('');
      });
    })
  );
}