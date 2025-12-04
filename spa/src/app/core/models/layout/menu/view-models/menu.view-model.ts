import { inject } from '@angular/core';
import { GetPermissionsUseCase } from '@core-use-cases/home/get-permissions.use-case';
import { GetMenuUseCase } from '@core-use-cases/home/get-menu.use-case';
import { StorageSetting } from '@shared/storage/storage.setting';
import { ViMenu } from '../views/menu.view';

export class MenuViewModel {
	readonly storage = inject(StorageSetting);

	private readonly getMenu = inject(GetMenuUseCase);
	private readonly getPermissions = inject(GetPermissionsUseCase);

	menu: ViMenu[] = [];

	async onGetMenu(): Promise<void> {
		this.menu = await this.getMenu.execute();

		this.storage.menu = this.menu;
	}

	async onGetPermissions(): Promise<void> {
		const access = await this.getPermissions.execute();

		this.storage.access = access;
	}
}
