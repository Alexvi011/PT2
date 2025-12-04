import { inject, Injectable, OnDestroy } from '@angular/core';
import { HttpRequestProvider } from '@infrastructure/providers/http-request.provider';
import { HttpResponseProvider } from '@infrastructure/providers/http-response.provider';
import { ApiRoutes } from './api-routes.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Subscription } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ApiResponse } from '@domain/response/api-response';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { Query } from '@core-common/data-grid/requests/query.request';
import { ViProfileDetail } from '@core-modules/profiles/views/profile-detail.view';
import { ProfileRequest } from '@core-modules/profiles/requests/profile.request';
import { ViProfile } from '@core-modules/profiles/views/profile.view';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';

@Injectable({ providedIn: 'root' })
export class ProfilesService extends ProfilesRepository implements OnDestroy {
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

	override getAll(query: Query): Promise<ViGrid<ViProfile> | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.profiles.getAll}`;

		const params = this.httpRequest.buildQueryParams(query);

		return new Promise<ViGrid<ViProfile> | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViGrid<ViProfile>>(url, params)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViGrid<ViProfile>>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override getById(id: number): Promise<ViProfileDetail | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.profiles.getById, id)}`;

		return new Promise<ViProfileDetail | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViProfileDetail>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViProfileDetail>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override create(request: ProfileRequest): Promise<number> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.profiles.create}`;

		return new Promise<number>((resolve) => {
			this.subscription = this.httpRequest
				.post<number>(url, request)
				.subscribe(
					(response: HttpResponse<ApiResponse<number>>): void => {
						resolve(this.httpResponse.decode(response) ?? 0);
					},
				);
		});
	}

	override update(id: number, request: ProfileRequest): Promise<boolean> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.profiles.update, id)}`;

		return new Promise<boolean>((resolve) => {
			this.subscription = this.httpRequest
				.put<boolean>(url, request)
				.subscribe(
					(response: HttpResponse<ApiResponse<boolean>>): void => {
						resolve(this.httpResponse.decode(response) ?? false);
					},
				);
		});
	}

	override delete(id: number): Promise<boolean> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.profiles.delete, id)}`;

		return new Promise<boolean>((resolve) => {
			this.subscription = this.httpRequest
				.delete<boolean>(url)
				.subscribe(
					(response: HttpResponse<ApiResponse<boolean>>): void => {
						resolve(this.httpResponse.decode(response) ?? false);
					},
				);
		});
	}

	override getDropdown(): Promise<ViDropdown[]> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.profiles.dropdown}`;

		return new Promise<ViDropdown[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViDropdown[]>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViDropdown[]>>,
					): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}
}
