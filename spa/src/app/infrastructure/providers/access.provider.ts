import { inject, Injectable } from '@angular/core';
import { ViPermission } from '@core-layout/menu/views/permission.view';
import { FunctionKey } from '@core-layout/menu/enums/function.key';
import { FunctionType } from '@core-layout/menu/function.type';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { StorageSetting } from '@shared/storage/storage.setting';

@Injectable({ providedIn: 'root' })
export class AccessProvider {
	private readonly storage = inject(StorageSetting);

	constructor() {}

	getPermissions(screenId: ScreenKey): FunctionType {
		const access: ViPermission | undefined = this.getScreen(screenId);

		if (!access) {
			return this.defaulPermissions();
		}

		return this.buildPermissions(access.functions);
	}

	canNavigate(sreenId: ScreenKey, functionId: FunctionKey): boolean {
		const access: ViPermission | undefined = this.getScreen(sreenId);

		if (!access) {
			return false;
		}

		return access.functions.includes(functionId);
	}

	private getScreen(id: ScreenKey): ViPermission | undefined {
		return this.storage.access.find((x) => x.id === id);
	}

	private buildPermissions(functions: FunctionKey[]): FunctionType {
		const permissions = this.defaulPermissions();

		for (const item of functions) {
			switch (item) {
				case FunctionKey.read:
					permissions.read = true;
					break;
				case FunctionKey.detail:
					permissions.detail = true;
					break;
				case FunctionKey.create:
					permissions.create = true;
					break;
				case FunctionKey.update:
					permissions.update = true;
					break;
				case FunctionKey.delete:
					permissions.delete = true;
					break;
			}
		}

		return permissions;
	}

	private defaulPermissions(): FunctionType {
		return {
			read: false,
			detail: false,
			create: false,
			update: false,
			delete: false,
		};
	}
}
