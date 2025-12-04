import { inject, Injectable, OnDestroy } from '@angular/core';
import { HttpRequestProvider } from '@infrastructure/providers/http-request.provider';
import { HttpResponseProvider } from '@infrastructure/providers/http-response.provider';
import { ApiRoutes } from './api-routes.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Subscription } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ApiResponse } from '@domain/response/api-response';
import { HomeRepository } from '@domain/repositories/home.repository';
import { ViMenu } from '@core-layout/menu/views/menu.view';
import { ViPermission } from '@core-layout/menu/views/permission.view';

@Injectable({ providedIn: 'root' })
export class HomeService extends HomeRepository implements OnDestroy {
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

	override getMenu(): Promise<ViMenu[]> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.home.menu}`;

		return new Promise<ViMenu[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViMenu[]>(url)
				.subscribe(
					(response: HttpResponse<ApiResponse<ViMenu[]>>): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}

	override getAcces(): Promise<ViPermission[]> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.home.permissions}`;

		return new Promise<ViPermission[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViPermission[]>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViPermission[]>>,
					): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}
}
