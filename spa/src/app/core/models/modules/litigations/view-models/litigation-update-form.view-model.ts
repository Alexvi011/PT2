import { inject } from '@angular/core';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { FunctionType } from '@core-layout/menu/function.type';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { LitigationFormViewModel } from './litigation-form.view-model';
import { SubjectKey } from '../enums/subject.key';
import { MateriaType } from '../materia.type';
import { AdministrationTypeKey } from '../enums/administration-type.key';
import { GetLitigationUseCase } from '@core-use-cases/litigations/get-litigation.use-case';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { ViLitigationDetail } from '../views/litigation-detail.view';
import { CloseLitigationUseCase } from '@core-use-cases/litigations/close-litigation.use-case';
import { ConcludeLitigationUseCase } from '@core-use-cases/litigations/conclude-litigation.use-case';

export class LitigationUpdateFormViewModel extends LitigationFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getLitigation = inject(GetLitigationUseCase);
	private readonly closeLitigation = inject(CloseLitigationUseCase);
	private readonly concludeLitigation = inject(ConcludeLitigationUseCase);

	private readonly permission: FunctionType;

	private _id: number = 0;
	get litigationId(): number {
		return this._id;
	}
	set litigationId(value: number) {
		this._id = value;
	}

	constructor() {
		super();

		this.permission = this.access.getPermissions(ScreenKey.litigation);
	}

	async onGetLitigation(): Promise<ViLitigationDetail | undefined> {
		if (!this.permission.detail) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return undefined;
		}

		return this.getLitigation.execute(this._id);
	}

	async onCloseLitigation(): Promise<boolean> {
		if (!this.permission.update) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return this.closeLitigation.execute(this._id);
	}

	async onConcludeLitigation(): Promise<boolean> {
		if (!this.permission.update) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return this.concludeLitigation.execute(this._id);
	}

	getTabs(subjectId: SubjectKey, administrationId: AdministrationTypeKey) {
		const subject: MateriaType | undefined =
			this.subjectsConfiguration.find((x) => x.id === subjectId);

		if (!subject) {
			return [];
		}

		let tabs = subject.tabs;

		if (subjectId == SubjectKey.administrative) {
			switch (administrationId) {
				case AdministrationTypeKey.administrativeProcedures:
					tabs = tabs.filter((x) => x.key != 2 && x.key != 7);
					break;

				case AdministrationTypeKey.publicProcurement:
					tabs = tabs.filter((x) => x.key != 4);
					break;
				default:
					break;
			}
		}

		return tabs;
	}
}
