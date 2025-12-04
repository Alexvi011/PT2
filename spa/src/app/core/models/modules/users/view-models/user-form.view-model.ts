import { inject } from '@angular/core';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { GetUserByIdUseCase } from '@core-use-cases/users/get-user.use-case';
import { CreateUserUseCase } from '@core-use-cases/users/create-user.use-case';
import { UpdateUserUseCase } from '@core-use-cases/users/update-user.use-case';
import { CreateUserRequest } from '../requests/user-create.request';
import { UpdateUserRequest } from '../requests/user-update.request';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { DropdownProfilesUseCase } from '@core-use-cases/profiles/dropdown-profiles.use-case';
import { ValidateUserUseCase } from '@core-use-cases/users/validate-user.use-case';
import { UnidadesAdministrativasKey } from '../enums/unidades-administrativas.key';
import { ViUserDetail } from '../views/user-detail.view';

export class UserFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getUser = inject(GetUserByIdUseCase);
	private readonly createUser = inject(CreateUserUseCase);
	private readonly updateUser = inject(UpdateUserUseCase);
	private readonly validateUser = inject(ValidateUserUseCase);

	private readonly getProfiles = inject(DropdownProfilesUseCase);

	private readonly permission: FunctionType;

	private readonly configuration = AppConfiguration;

	profiles: ViDropdown[] = [];
	administrativeUnits: ViDropdown[] = [];

	private _id: number = 0;
	get userId(): number {
		return this._id;
	}
	set userId(value: number) {
		this._id = value;
	}

	get isCreation(): boolean {
		return this._id === 0;
	}

	private _isUserValid: boolean = false;
	get isUserValid(): boolean {
		if (!this.isCreation) {
			return true;
		}

		return this._isUserValid;
	}
	set isUserValid(value: boolean) {
		this._isUserValid = value;
	}

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.users);
	}

	async onGetDropdowns(): Promise<void> {
		this.administrativeUnits = this.configuration.getDropdownFromEnum(
			UnidadesAdministrativasKey,
		);

		this.profiles = await this.getProfiles.execute();
	}

	async onGetUser(): Promise<ViUserDetail | undefined> {
		if (!this.permission.detail) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return undefined;
		}

		return this.getUser.execute(this._id);
	}

	async onCreateUser(request: CreateUserRequest): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createUser.execute(request);
	}

	async onUpdateUser(request: UpdateUserRequest): Promise<boolean> {
		if (!this.permission.update) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return this.updateUser.execute(this._id, request);
	}

	async onValidateEmployee(id: number) {
		const user = await this.validateUser.execute(id);

		if (!user) {
			this._isUserValid = false;

			return {};
		}

		this._isUserValid = true;

		return user;
	}
}
