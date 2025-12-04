import { inject, Injectable } from '@angular/core';
import { GridViewModel } from '@core-common/data-grid/view-models/grid.view-model';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { RouteResource } from '@shared/routes/route.resource';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { GetInstrumentsUseCase } from '@core-use-cases/corporates/get-instruments.use-case';
import { DeleteInstrumentUseCase } from '@core-use-cases/corporates/delete-instrument.use-case';
import { InstrumentDataGrid } from '../instrument.data-grid';

@Injectable({ providedIn: 'root' })
export class InstrumentViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getInstruments = inject(GetInstrumentsUseCase);
	private readonly deleteInstrument = inject(DeleteInstrumentUseCase);

	private readonly permission: FunctionType;

	private readonly configuration = AppConfiguration;

	datagrid: GridViewModel;

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.corporate);

		this.datagrid = new GridViewModel(
			InstrumentDataGrid,
			this.permission,
			RouteResource.path.corporates,
		);
	}

	async onGetInstruments(): Promise<void> {
		if (!this.permission.read) {
			this.alert.warn(this.configuration.language.warn.authorization);

			return Promise.reject(
				this.configuration.language.warn.authorization,
			);
		}

		const data = await this.getInstruments.execute(this.datagrid.paging);

		this.datagrid.information(data);
	}

	async onDeleteInstrument(id: number): Promise<boolean> {
		if (!this.permission.delete) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return await this.deleteInstrument.execute(id);
	}
}
