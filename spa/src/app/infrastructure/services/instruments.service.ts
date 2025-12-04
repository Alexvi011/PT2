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
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';
import { ViInstrument } from '@core-modules/corporates/views/instrument.view';
import { ViInstrumentDetail } from '@core-modules/corporates/views/instrument-detail.view';
import { CreateInstrumentRequest } from '@core-modules/corporates/requests/instrument-create.request';
import { CreateGeneralInformationRequest } from '@core-modules/corporates/requests/general-information-reate.request';
import { ViGeneralInformationDetail } from '@core-modules/corporates/views/general-infomation-detail.view';

@Injectable({ providedIn: 'root' })
export class InstrumentsService
	extends InstrumentsRepository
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

	override getAll(query: Query): Promise<ViGrid<ViInstrument> | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.instruments.getAll}`;

		const params = this.httpRequest.buildQueryParams(query);

		return new Promise<ViGrid<ViInstrument> | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViGrid<ViInstrument>>(url, params)
				.subscribe(
					(
						response: HttpResponse<
							ApiResponse<ViGrid<ViInstrument>>
						>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override getById(id: number): Promise<ViInstrumentDetail | undefined> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.instruments.getById, id)}`;

		return new Promise<ViInstrumentDetail | undefined>((resolve) => {
			this.subscription = this.httpRequest
				.get<ViInstrumentDetail>(url)
				.subscribe(
					(
						response: HttpResponse<ApiResponse<ViInstrumentDetail>>,
					): void => {
						resolve(this.httpResponse.decode(response, false));
					},
				);
		});
	}

	override create(request: CreateInstrumentRequest): Promise<number> {
		const url: string = `${AppConfiguration.env.apiUrl}/${ApiRoutes.instruments.create}`;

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

	override delete(id: number): Promise<boolean> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.instruments.delete, id)}`;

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

	override createGeneralInformation(
		instrumentId: number,
		request: CreateGeneralInformationRequest,
	): Promise<number> {
		const url: string = `${AppConfiguration.env.apiUrl}/${this.httpRequest.stringFormat(ApiRoutes.instruments.generalInformation.create, instrumentId)}`;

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

	override getGeneralInformationById(
		instrumentId: number,
	): Promise<ViGeneralInformationDetail | undefined> {
		const path: string = `${this.httpRequest.stringFormat(ApiRoutes.instruments.generalInformation.getById, instrumentId)}`;
		const url: string = `${AppConfiguration.env.apiUrl}/${path}`;

		return new Promise<ViGeneralInformationDetail | undefined>(
			(resolve) => {
				this.subscription = this.httpRequest
					.get<ViGeneralInformationDetail>(url)
					.subscribe(
						(
							response: HttpResponse<
								ApiResponse<ViGeneralInformationDetail>
							>,
						): void => {
							resolve(this.httpResponse.decode(response, false));
						},
					);
			},
		);
	}
}
