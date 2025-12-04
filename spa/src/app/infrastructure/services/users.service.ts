import { inject, Injectable, OnDestroy } from '@angular/core';
import { HttpRequestProvider } from '@infrastructure/providers/http-request.provider';
import { HttpResponseProvider } from '@infrastructure/providers/http-response.provider';
import { ApiRoutes } from './api-routes.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Subscription } from 'rxjs';
import { HttpResponse } from '@angular/common/http';
import { ApiResponse } from '@domain/response/api-response';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { Query } from '@core-common/data-grid/requests/query.request';
import { ViUserDetail } from '@core-modules/users/views/user-detail.view';
import { ViUser } from '@core-modules/users/views/user.view';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { UsersRepository } from '@domain/repositories/users.repository';
import { CreateUserRequest } from '@core-modules/users/requests/user-create.request';
import { UpdateUserRequest } from '@core-modules/users/requests/user-update.request';

@Injectable({ providedIn: 'root' })
export class UsersService extends UsersRepository implements OnDestroy {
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

	override getAll(query: Query): Promise<ViGrid<ViUser> | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.users.getAll}`;

		const params = this.httpRequest.buildQueryParams(query);

		return new Promise<ViGrid<ViUser> | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViGrid<ViUser>>(url, params)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViGrid<ViUser>>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override getById(id: number): Promise<ViUserDetail | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.users.getById, id)}`;

		return new Promise<ViUserDetail | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViUserDetail>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViUserDetail>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override create(request: CreateUserRequest): Promise<number> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.users.create}`;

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

	override update(id: number, request: UpdateUserRequest): Promise<boolean> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.users.update, id)}`;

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
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.users.delete, id)}`;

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
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.users.dropdown}`;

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

	override validate(employee: number): Promise<ViUserDetail | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.users.validate, employee)}`;

		return new Promise<ViUserDetail | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViUserDetail>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViUserDetail>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}
}
