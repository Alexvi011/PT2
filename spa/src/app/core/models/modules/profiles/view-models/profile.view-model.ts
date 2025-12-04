import { inject } from '@angular/core';
import { GridViewModel } from '@core-common/data-grid/view-models/grid.view-model';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { RouteResource } from '@shared/routes/route.resource';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { ProfileDataGrid } from '../profile.data-grid';
import { GetProfilesUseCase } from '@core-use-cases/profiles/get-profiles.use-case';
import { DeleteProfileUseCase } from '@core-use-cases/profiles/delete-profile.use-case';

export class ProfileViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getProfiles = inject(GetProfilesUseCase);
	private readonly deleteProfile = inject(DeleteProfileUseCase);

	private readonly permission: FunctionType;

	private readonly configuration = AppConfiguration;

	datagrid: GridViewModel;

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.profiles);

		this.datagrid = new GridViewModel(
			ProfileDataGrid,
			this.permission,
			RouteResource.path.profiles,
		);
	}

	async onGetProfiles(): Promise<void> {
		if (!this.permission.read) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return;
		}

		const data = await this.getProfiles.execute(this.datagrid.paging);

		this.datagrid.information(data);
	}

	async onDeleteProfile(id: number): Promise<boolean> {
		if (!this.permission.delete) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return await this.deleteProfile.execute(id);
	}
}
