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
import { LitigationsRepository } from '@domain/repositories/litigations.repository';
import { ViLitigation } from '@core-modules/litigations/views/litigation.view';
import { CreateLitigationRequest } from '@core-modules/litigations/requests/litigation-create.request';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { IdentificationRequest } from '@core-modules/litigations/requests/identification.request';
import { ViIdentificationDetail } from '@core-modules/litigations/views/identification-detail.view';
import { ViTotalLitigations } from '@core-modules/litigations/views/total-litigations.view';
import { ViHighRiskLitigations } from '@core-modules/litigations/views/high-risk-litigations.view';
import { ViAccountsReceivableLitigations } from '@core-modules/litigations/views/accounts-receivable-litigations.view';
import { ViRemedyDetail } from '@core-modules/litigations/views/remedy-detail.view';
import { RemedyRequest } from '@core-modules/litigations/requests/remedy.request';

@Injectable({ providedIn: 'root' })
export class LitigationsService
	extends LitigationsRepository
	implements OnDestroy
{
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

	override getAll(query: Query): Promise<ViGrid<ViLitigation> | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.litigations.getAll}`;

		const params = this.httpRequest.buildQueryParams(query);

		return new Promise<ViGrid<ViLitigation> | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViGrid<ViLitigation>>(url, params)
				.subscribe(
					(
						response: HttpResponse<
							ApiResponse<ViGrid<ViLitigation>>
						>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override getById(
		litigationId: number,
	): Promise<ViLitigationDetail | undefined> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.getById, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

		return new Promise<ViLitigationDetail | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViLitigationDetail>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViLitigationDetail>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override create(request: CreateLitigationRequest): Promise<number> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.litigations.create}`;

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

	override delete(litigationId: number): Promise<boolean> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.delete, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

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

	override close(litigationId: number): Promise<boolean> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.close, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

		return new Promise<boolean>((resolve) => {
			this.subscription = this.httpRequest
				.patch<boolean>(url)
				.subscribe(
					(response: HttpResponse<ApiResponse<boolean>>): void => {
						resolve(this.httpResponse.decode(response) ?? false);
					},
				);
		});
	}

	override conclude(litigationId: number): Promise<boolean> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.conclude, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

		return new Promise<boolean>((resolve) => {
			this.subscription = this.httpRequest
				.patch<boolean>(url)
				.subscribe(
					(response: HttpResponse<ApiResponse<boolean>>): void => {
						resolve(this.httpResponse.decode(response) ?? false);
					},
				);
		});
	}

	override getIdentificationById(
		litigationId: number,
	): Promise<ViIdentificationDetail | undefined> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.identification.getById, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

		return new Promise<ViIdentificationDetail | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViIdentificationDetail>(url)
				.subscribe(
					(
						response: HttpResponse<
							ApiResponse<ViIdentificationDetail>
						>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override createIdentification(
		litigationId: number,
		request: IdentificationRequest,
	): Promise<number> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.identification.create, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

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

	override updateIdentification(
		litigationId: number,
		identificationId: number,
		request: IdentificationRequest,
	): Promise<boolean> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.identification.update, litigationId, identificationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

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

	override getRemedies(litigationId: number): Promise<ViRemedyDetail[]> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.remedy.getAll, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

		return new Promise<ViRemedyDetail[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViRemedyDetail[]>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViRemedyDetail[]>>,
					): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}

	override createRemedy(
		litigationId: number,
		request: RemedyRequest,
	): Promise<number> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.litigations.remedy.create, litigationId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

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

	override getTotalLitigationsDashboard(): Promise<ViTotalLitigations[]> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.litigations.totalDashboard}`;

		return new Promise<ViTotalLitigations[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViTotalLitigations[]>(url)
				.subscribe(
					(
						response: HttpResponse<
							ApiResponse<ViTotalLitigations[]>
						>,
					): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}

	override getHighRiskLitigationsDashboard(): Promise<
		ViHighRiskLitigations[]
	> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.litigations.riskDashboard}`;

		return new Promise<ViHighRiskLitigations[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViHighRiskLitigations[]>(url)
				.subscribe(
					(
						response: HttpResponse<
							ApiResponse<ViHighRiskLitigations[]>
						>,
					): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}

	override getAccountsReceivableLitigationsDashboard(): Promise<
		ViAccountsReceivableLitigations[]
	> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.litigations.accountDashboard}`;

		return new Promise<ViAccountsReceivableLitigations[]>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViAccountsReceivableLitigations[]>(url)
				.subscribe(
					(
						response: HttpResponse<
							ApiResponse<ViAccountsReceivableLitigations[]>
						>,
					): void => {
						resolve(
							this.httpResponse.decode(response, false) ?? [],
						);
					},
				);
		});
	}
}
