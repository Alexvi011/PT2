import { inject, Injectable } from '@angular/core';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { GetInstrumentUseCase } from '@core-use-cases/corporates/get-instrument.use-case';
import { ViInstrumentDetail } from '../views/instrument-detail.view';
import { InstrumentFormViewModel } from './instrument-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';

@Injectable({ providedIn: 'root' })
export class InstrumentUpdateFormViewModel extends InstrumentFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getInstrument = inject(GetInstrumentUseCase);

	private readonly permission: FunctionType;

	private _id: number = 0;
	get instrumentId(): number {
		return this._id;
	}
	set instrumentId(value: number) {
		this._id = value;
	}

	communicationType: ViDropdown[] = [];

	constructor() {
		super();

		this.permission = this.access.getPermissions(ScreenKey.corporate);
	}

	async onGetInstrument(): Promise<ViInstrumentDetail | undefined> {
		if (!this.permission.detail) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return undefined;
		}

		return this.getInstrument.execute(this._id);
	}

	onGetDropdowns() {
		this.communicationType = this.getCommunicationTypeOptions();
	}

	getTabs() {
		let tabs = [
			{
				key: 1,
				value: this.configuration.language.tab.generalInformation,
			},
			{
				key: 2,
				value: this.configuration.language.tab.parts,
			},
			{
				key: 3,
				value: this.configuration.language.tab.information,
			},
			{
				key: 4,
				value: this.configuration.language.tab.documentation,
			},
			{
				key: 5,
				value: this.configuration.language.tab.technicalData,
			},
		];

		return tabs;
	}
}
