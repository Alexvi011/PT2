import { inject, Injectable, OnDestroy } from '@angular/core';
import { HttpRequestProvider } from '@infrastructure/providers/http-request.provider';
import { HttpResponseProvider } from '@infrastructure/providers/http-response.provider';
import { SessionRepository } from '@domain/repositories/session.repository';
import { LoginRequest } from '@core-session/login.request';
import { ViSession } from '@core-session/session.view';
import { ApiRoutes } from './api-routes.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Subscription } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ApiResponse } from '@domain/response/api-response';

@Injectable({ providedIn: 'root' })
export class SessionService extends SessionRepository implements OnDestroy {
	private subscription: Subscription | undefined;

	private readonly httpRequest = inject(HttpRequestProvider);
	private readonly httpResponse = inject(HttpResponseProvider);

	constructor() {
		super();
	}

	ngOnDestroy() {
		if (this.subscription) {
			this.subscription.unsubscribe();
		}
	}

	override login(request: LoginRequest): Promise<ViSession | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.session.login}`;

		return new Promise<ViSession | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.post<ViSession>(url, request)
				.subscribe(
					(response: HttpResponse<ApiResponse<ViSession>>): void => {
						resolve(this.httpResponse.decode(response));
					},
				);
		});
	}
}
