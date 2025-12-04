import { catchError, EMPTY, Observable, tap } from 'rxjs';
import { inject } from '@angular/core';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import {
	HttpErrorResponse,
	HttpEvent,
	HttpHandlerFn,
	HttpRequest,
	HttpEventType,
} from '@angular/common/http';
import { AlertProvider } from './alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';

export function HttpInterceptorProvider(
	req: HttpRequest<unknown>,
	next: HttpHandlerFn,
): Observable<HttpEvent<unknown>> {
	const spinner = inject(SpinnerProvider);
	const alert = inject(AlertProvider);
	const configuration = AppConfiguration;

	return next(req).pipe(
		tap((event) => {
			if (event.type === HttpEventType.Response) {
				console.log('HTTP response', event.status, 'en', req.url);
			}
		}),
		catchError((error: HttpErrorResponse) => {
			spinner.onIsVisible(false);

			if (
				!configuration.settings.httpResponseCodes.includes(error.status)
			) {
				alert.error(configuration.language.error.unknown);
			}

			let messageError: string;

			switch (error.status) {
				case 0:
					messageError = configuration.language.error.httpCode000;
					break;
				case 400:
					messageError = configuration.language.error.httpCode400;
					break;
				case 401:
					messageError = configuration.language.error.httpCode401;
					break;
				case 404:
					messageError = configuration.language.error.httpCode404;
					break;
				case 405:
					messageError = configuration.language.error.httpCode405;
					break;
				case 406:
					messageError = configuration.language.error.httpCode406;
					break;
				case 409:
					messageError = configuration.language.error.httpCode409;
					break;
				case 422:
					messageError = configuration.language.error.httpCode422;
					break;
				case 500:
					messageError = configuration.language.error.httpCode500;
					break;
				default:
					messageError = configuration.language.error.unhandled;
					break;
			}

			alert.error(messageError);

			return EMPTY;
		}),
	);
}
