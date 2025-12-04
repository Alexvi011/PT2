import { inject, Injectable } from '@angular/core';
import { HttpHeaders, HttpResponse } from '@angular/common/http';
import { ApiResponse } from '@domain/response/api-response';
import { StorageSetting } from '@shared/storage/storage.setting';
import { AlertProvider } from './alert.provider';
import { AlertKey } from '@core-common/alert/alert.key';
import { ApiErrorKey } from '@domain/response/api-error.key';

@Injectable({ providedIn: 'root' })
export class HttpResponseProvider {
	private readonly storage = inject(StorageSetting);
	private readonly alert = inject(AlertProvider);

	constructor() {}

	decode<TData>(
		httpResponse: HttpResponse<ApiResponse<TData>>,
		showAlert: boolean = true,
	): TData | undefined {
		this.setToken(httpResponse.headers);

		if (httpResponse.body == null) {
			return undefined;
		}

		const response = httpResponse.body;

		let message: string | undefined;
		let alertType: AlertKey;

		switch (response.errorId) {
			case ApiErrorKey.authentication:
				showAlert = true;
				alertType = AlertKey.warn;
				message = 'Sessión invalida';
				break;

			case ApiErrorKey.authorization:
				showAlert = true;
				alertType = AlertKey.warn;
				message = 'Función invalida';
				break;

			case ApiErrorKey.availability:
				showAlert = true;
				alertType = AlertKey.warn;
				message = 'Función no disponible';
				break;

			case ApiErrorKey.validation:
				showAlert = true;
				alertType = AlertKey.error;
				message = 'Modelo incorrecto';
				break;

			case ApiErrorKey.absence:
				showAlert = true;
				alertType = AlertKey.error;
				message = 'Registro No existe';
				break;

			case ApiErrorKey.duplication:
				showAlert = true;
				alertType = AlertKey.error;
				message = 'Registro repetido';
				break;

			case ApiErrorKey.failure:
				showAlert = true;
				alertType = AlertKey.error;
				message = 'Error general';
				break;

			case ApiErrorKey.none:
			default:
				alertType = AlertKey.success;
				break;
		}

		if (showAlert) {
			message = message ?? response.description;

			this.onSendAlert(alertType, message);
		}

		return response.data;
	}

	private setToken(httpHeaders: HttpHeaders) {
		this.storage.jwtToken = httpHeaders.get('Auth-Token') ?? '';
	}

	private onSendAlert(alertType: AlertKey, message: string) {
		switch (alertType) {
			case AlertKey.success:
				this.alert.success(message);
				break;

			case AlertKey.warn:
				this.alert.warn(message);
				break;

			case AlertKey.error:
				this.alert.error(message);
				break;

			case AlertKey.info:

			default:
				this.alert.info(message);
				break;
		}
	}
}
