import { inject } from '@angular/core';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { GetProfileByIdUseCase } from '@core-use-cases/profiles/get-profile.use-case';
import { CreateProfileUseCase } from '@core-use-cases/profiles/create-profile.use-case';
import { UpdateProfileUseCase } from '@core-use-cases/profiles/update-profile.use-case';
import { ProfileRequest } from '../requests/profile.request';
import { ViProfileDetail } from '../views/profile-detail.view';

export class ProfileFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getProfile = inject(GetProfileByIdUseCase);
	private readonly createProfile = inject(CreateProfileUseCase);
	private readonly updateProfile = inject(UpdateProfileUseCase);

	private readonly permission: FunctionType;

	private readonly configuration = AppConfiguration;

	private _id: number = 0;
	get profileId(): number {
		return this._id;
	}
	set profileId(value: number) {
		this._id = value;
	}

	get isCreation(): boolean {
		return this._id === 0;
	}

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.profiles);
	}

	async onGetProfile(): Promise<ViProfileDetail | undefined> {
		if (!this.permission.detail) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return undefined;
		}

		return this.getProfile.execute(this._id);
	}

	async onCreateProfile(request: ProfileRequest): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createProfile.execute(request);
	}

	async onUpdateProfile(request: ProfileRequest): Promise<boolean> {
		if (!this.permission.update) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return this.updateProfile.execute(this._id, request);
	}
}
