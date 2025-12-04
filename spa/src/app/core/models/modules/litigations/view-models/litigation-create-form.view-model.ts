import { inject } from '@angular/core';
import { LitigationFormViewModel } from './litigation-form.view-model';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { CreateLitigationRequest } from '../requests/litigation-create.request';
import { CreateLitigationUseCase } from '@core-use-cases/litigations/create-litigation.use-case';

export class LitigationCreateFormViewModel extends LitigationFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly createLitigation = inject(CreateLitigationUseCase);

	private readonly permission: FunctionType;

	clasifications: ViDropdown[] = [];
	subjects: ViDropdown[] = [];
	administrations: ViDropdown[] = [];

	get isCreation(): boolean {
		return true;
	}

	constructor() {
		super();

		this.permission = this.access.getPermissions(ScreenKey.litigation);
	}

	onGetDropdowns() {
		this.clasifications = this.getClasificationOptions();
		this.subjects = this.getSubjectOptions();
		this.administrations = this.getAdministrationOptions();
	}

	async onCreateLitigation(
		request: CreateLitigationRequest,
	): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createLitigation.execute(request);
	}
}
