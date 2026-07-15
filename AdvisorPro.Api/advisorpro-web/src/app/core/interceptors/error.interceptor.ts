import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { AuthService } from "../services/auth.service";
import { Router } from "@angular/router";
import { MatSnackBar } from "@angular/material/snack-bar";
import { catchError, throwError } from "rxjs";

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
    const authService = inject(AuthService);
    const router = inject(Router);
    const snackBar = inject(MatSnackBar);

    const isAuthEndpoint =
        req.url.includes('/account/login') ||
        req.url.includes('/account/refresh') ||
        req.url.includes('/account/logout');

    return next(req).pipe(
        catchError((err: unknown) => {
            if (err instanceof HttpErrorResponse) {
                if (err.status === 401 && !isAuthEndpoint) {
                    // 401 Unauthorized
                    authService.logout();
                    snackBar.open("Session expired. Please login again.", "Close", {
                        duration: 3000
                    });
                    router.navigate(['/login'], {
                        queryParams: { returnUrl: router.url }
                    });
                }
                else if (err.status === 403) {
                    //403 Forbidden
                    snackBar.open("You do not have permission to perform this action.", "Close", {
                        duration: 3000
                    });
                }
                else if (err.status >= 500) {
                    snackBar.open("Server error. Please try again later.", "Close", {
                        duration: 3000
                    });
                }
            }
            return throwError(() => err);
        })
    );
}