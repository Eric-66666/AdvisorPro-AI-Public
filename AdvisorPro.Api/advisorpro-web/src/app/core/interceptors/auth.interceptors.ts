import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { AuthService } from "../services/auth.service";
import { catchError, switchMap, throwError } from "rxjs";

export const authInterceptor: HttpInterceptorFn = (req, next) => {
    const authService = inject(AuthService);
    const token = authService.getToken();

    const isAuthEndpoint =
        req.url.includes('/account/login') ||
        req.url.includes('/account/refresh') ||
        req.url.includes('/account/logout');

    const authReq =
        token && !isAuthEndpoint
            ? req.clone({
                setHeaders: {
                    Authorization: `Bearer ${token}`
                }
            })
            : req;

    return next(authReq).pipe(
        catchError((err: unknown) => {
            //refresh
            if (err instanceof HttpErrorResponse &&
                err.status === 401 &&
                !isAuthEndpoint
            ) {
                //jwt token expired, and try refreshing
                return authService.refresh().pipe(
                    switchMap(res => {
                        const retryReq = req.clone({
                            setHeaders: { Authorization: `Bearer ${res.accessToken}` }
                        });
                        return next(retryReq);
                    }),
                    //jwt and refresh token expired
                    catchError(refreshErr => {
                        authService.logout();
                        return throwError(() => refreshErr);
                    })
                );
            }

            return throwError(() => err);
        })
    );
};