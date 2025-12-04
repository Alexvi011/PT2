import { inject } from '@angular/core';
import { GridViewModel } from '@core-common/data-grid/view-models/grid.view-model';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { RouteResource } from '@shared/routes/route.resource';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { GetLitigationsUseCase } from '@core-use-cases/litigations/get-litigations.use-case';
import { DeleteLitigationUseCase } from '@core-use-cases/litigations/delete-litigation.use-case';
import { LitigationDataGrid } from '../litigation.data-grid';

export class LitigationViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getLitigations = inject(GetLitigationsUseCase);
	private readonly deleteLitigation = inject(DeleteLitigationUseCase);

	private readonly permission: FunctionType;

	private readonly configuration = AppConfiguration;

	datagrid: GridViewModel;

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.litigation);

		this.datagrid = new GridViewModel(
			LitigationDataGrid,
			this.permission,
			RouteResource.path.litigations,
		);
	}

	async onGetLitigations(): Promise<void> {
		if (!this.permission.read) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return;
		}

		const data = await this.getLitigations.execute(this.datagrid.paging);

		this.datagrid.information(data);
	}

	async onDeleteLitigation(id: number): Promise<boolean> {
		if (!this.permission.delete) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return await this.deleteLitigation.execute(id);
	}
}
