import { inject } from '@angular/core';
import { GridViewModel } from '@core-common/data-grid/view-models/grid.view-model';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { RouteResource } from '@shared/routes/route.resource';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { GetUsersUseCase } from '@core-use-cases/users/get-users.use-case';
import { DeleteUserUseCase } from '@core-use-cases/users/delete-user.use-case';
import { UserDataGrid } from '@core-modules/users/user.data-grid';

export class UserViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getUsers = inject(GetUsersUseCase);
	private readonly deleteUser = inject(DeleteUserUseCase);

	private readonly permission: FunctionType;

	private readonly configuration = AppConfiguration;

	datagrid: GridViewModel;

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.users);

		this.datagrid = new GridViewModel(
			UserDataGrid,
			this.permission,
			RouteResource.path.users,
		);
	}

	async onGetUsers(): Promise<void> {
		if (!this.permission.read) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return;
		}

		const data = await this.getUsers.execute(this.datagrid.paging);

		this.datagrid.information(data);
	}

	async onDeleteUser(id: number): Promise<boolean> {
		if (!this.permission.delete) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return await this.deleteUser.execute(id);
	}
}
