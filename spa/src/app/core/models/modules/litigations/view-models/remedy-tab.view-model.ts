import { inject } from '@angular/core';
import { FunctionType } from '@core-layout/menu/function.type';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { RemedyRequest } from '../requests/remedy.request';
import { ViRemedyDetail } from '../views/remedy-detail.view';
import { CreateRemedyUseCase } from '@core-use-cases/litigations/create-remedy.use-case';
import { GetRemediesUseCase } from '@core-use-cases/litigations/get-remedies.use-case';

export class RemedyTabViewModel extends LitigationFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getRemedies = inject(GetRemediesUseCase);
	private readonly createRemedy = inject(CreateRemedyUseCase);

	private _permission: FunctionType;
	get permission(): FunctionType {
		return this._permission;
	}
	set permission(value: FunctionType) {
		this._permission = value;
	}

	judicialAuthorities: ViDropdown[] = [];

	constructor() {
		super();

		this._permission = this.access.getPermissions(ScreenKey.litigation);
	}

	onGetDropdowns(): void {
		this.judicialAuthorities = this.getJudicialAuthorityOptions();
	}

	async onGetRemedies(litigationId: number): Promise<ViRemedyDetail[]> {
		if (!this.permission.read) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return [];
		}

		return this.getRemedies.execute(litigationId);
	}

	async onCreateRemedy(
		litigationId: number,
		request: RemedyRequest,
	): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createRemedy.execute(litigationId, request);
	}
}
