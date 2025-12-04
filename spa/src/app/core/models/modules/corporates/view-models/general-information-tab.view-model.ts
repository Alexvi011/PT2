import { inject, Injectable } from '@angular/core';
import { InstrumentFormViewModel } from './instrument-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { CreateGeneralInformationRequest } from '../requests/general-information-reate.request';
import { FunctionType } from '@core-layout/menu/function.type';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { CreateGeneralInformationUseCase } from '@core-use-cases/corporates/create-general-information.use-case';
import { GetGeneralInformationUseCase } from '@core-use-cases/corporates/get-general-information.use-case';
import { ViGeneralInformationDetail } from '../views/general-infomation-detail.view';

@Injectable({ providedIn: 'root' })
export class GeneralInformationTabViewModel extends InstrumentFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly createGeneralInformation = inject(
		CreateGeneralInformationUseCase,
	);
	private readonly getGeneralInformation = inject(
		GetGeneralInformationUseCase,
	);

	private _id: number = 0;
	get generalInformationId(): number {
		return this._id;
	}
	set generalInformationId(value: number) {
		this._id = value;
	}

	get isCreation(): boolean {
		return this._id === 0;
	}

	private _isGeneralInformationValid: boolean = false;
	get isGeneralinformationValid(): boolean {
		if (!this.isCreation) {
			return true;
		}

		return this._isGeneralInformationValid;
	}
	set isUserValid(value: boolean) {
		this._isGeneralInformationValid = value;
	}

	instrumentTypes: ViDropdown[] = [];

	private readonly permission: FunctionType;

	constructor() {
		super();

		this.permission = this.access.getPermissions(ScreenKey.litigation);
	}

	async onGetDropdowns(): Promise<void> {
		this.instrumentTypes = this.getInstrumentTypeOptions();
	}

	async onCreate(
		instrumentId: number,
		request: CreateGeneralInformationRequest,
	): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createGeneralInformation.execute(instrumentId, request);
	}

	async onGet(
		instrumentId: number,
	): Promise<ViGeneralInformationDetail | undefined> {
		if (!this.permission.detail) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return undefined;
		}

		return this.getGeneralInformation.execute(instrumentId);
	}
}
