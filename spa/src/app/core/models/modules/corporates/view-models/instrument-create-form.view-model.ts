import { inject, Injectable } from '@angular/core';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';

import { InstrumentFormViewModel } from './instrument-form.view-model';
import { CreateInstrumentUseCase } from '@core-use-cases/corporates/create-instrument.use-case';
import { CreateInstrumentRequest } from '../requests/instrument-create.request';

@Injectable({ providedIn: 'root' })
export class InstrumentCreateFormViewModel extends InstrumentFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly createInstrument = inject(CreateInstrumentUseCase);

	private readonly permission: FunctionType;

	communicationType: ViDropdown[] = [];

	get isCreation(): boolean {
		return true;
	}

	constructor() {
		super();

		this.permission = this.access.getPermissions(ScreenKey.corporate);
	}

	onGetDropdowns() {
		this.communicationType = this.getCommunicationTypeOptions();
	}

	async onCreateInstrument(
		request: CreateInstrumentRequest,
	): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createInstrument.execute(request);
	}
}
