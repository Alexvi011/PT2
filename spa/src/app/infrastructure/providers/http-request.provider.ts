import { Injectable } from '@angular/core';
import { ApiResponse } from '@domain/response/api-response';
import { Observable } from 'rxjs';
import { StorageSetting } from '@shared/storage/storage.setting';
import { Query } from '@core-common/data-grid/requests/query.request';
import {
	HttpClient,
	HttpHeaders,
	HttpParams,
	HttpResponse,
} from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class HttpRequestProvider {
	constructor(
		private readonly httpClient: HttpClient,
		private readonly storage: StorageSetting,
	) {}

	buildQueryParams(query: Query): HttpParams {
		return new HttpParams()
			.set('sh', query.search)
			.set('sc', query.sortColumn)
			.set('sd', query.sortDirection)
			.set('pn', query.pageNumber)
			.set('ps', query.pageSize);
	}

	stringFormat(...args: any[]): string {
		let newString: any = args[0];

		for (let i = 1; i < args.length; i++) {
			const regExp = new RegExp(`\\{${i - 1}\\}`, 'gm');
			newString = newString.replace(regExp, args[i]);
		}

		return newString;
	}

	get<TData>(
		url: string,
		params?: HttpParams,
	): Observable<HttpResponse<ApiResponse<TData>>> {
		const options = this.setOptions(params);

		return this.httpClient.get<ApiResponse<TData>>(
			url,
			options,
		) as Observable<HttpResponse<ApiResponse<TData>>>;
	}

	post<TData>(
		url: string,
		body: any = null,
	): Observable<HttpResponse<ApiResponse<TData>>> {
		const options = this.setOptions();

		return this.httpClient.post<ApiResponse<TData>>(
			url,
			body,
			options,
		) as Observable<HttpResponse<ApiResponse<TData>>>;
	}

	put<TData>(
		url: string,
		body: any = null,
	): Observable<HttpResponse<ApiResponse<TData>>> {
		const options = this.setOptions();

		return this.httpClient.put<ApiResponse<TData>>(
			url,
			body,
			options,
		) as Observable<HttpResponse<ApiResponse<TData>>>;
	}

	patch<TData>(
		url: string,
		body: any = null,
	): Observable<HttpResponse<ApiResponse<TData>>> {
		const options = this.setOptions();

		return this.httpClient.patch<ApiResponse<TData>>(
			url,
			body,
			options,
		) as Observable<HttpResponse<ApiResponse<TData>>>;
	}

	delete<TData>(url: string): Observable<HttpResponse<ApiResponse<TData>>> {
		const options = this.setOptions();

		return this.httpClient.delete<ApiResponse<TData>>(
			url,
			options,
		) as Observable<HttpResponse<ApiResponse<TData>>>;
	}

	private setHttpHeader(): HttpHeaders {
		const headerOptions = {
			'Content-Type': 'application/json',
			Authorization: this.storage.jwtToken
				? `Bearer ${this.storage.jwtToken}`
				: '',
		};

		return new HttpHeaders(headerOptions);
	}

	private setOptions(params?: HttpParams) {
		const options: any = {
			headers: this.setHttpHeader(),
			responseType: 'json',
			observe: 'response',
		};

		if (params) {
			options.params = params;
		}

		return options;
	}
}
