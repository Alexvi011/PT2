import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { SubjectKey } from '../enums/subject.key';
import { AdministrationTypeKey } from '../enums/administration-type.key';

export class ProcedureTabViewModel extends LitigationFormViewModel {
	private _isFollowupTypeEnabled: boolean = false;
	get isFollowupTypeEnabled(): boolean {
		return this._isFollowupTypeEnabled;
	}
	set isFollowupTypeEnabled(value: boolean) {
		this._isFollowupTypeEnabled = value;
	}

	private _isNotificationDateEnabled: boolean = false;
	get isNotificationDateEnabled(): boolean {
		return this._isNotificationDateEnabled;
	}
	set isNotificationDateEnabled(value: boolean) {
		this._isNotificationDateEnabled = value;
	}

	private _isResolutionDateEnabled: boolean = false;
	get isResolutionDateEnabled(): boolean {
		return this._isResolutionDateEnabled;
	}
	set isResolutionDateEnabled(value: boolean) {
		this._isResolutionDateEnabled = value;
	}

	private _isUndertakenActionsEnabled: boolean = false;
	get isUndertakenActionsEnabled(): boolean {
		return this._isUndertakenActionsEnabled;
	}
	set isUndertakenActionsEnabled(value: boolean) {
		this._isUndertakenActionsEnabled = value;
	}

	followups: ViDropdown[] = [];

	constructor() {
		super();
	}

	async onGetDropdowns(): Promise<void> {
		this.followups = this.getFollowUpTypeOptions();
	}

	onSetFieldConfiguration(
		subjectId: SubjectKey,
		administrationId: AdministrationTypeKey,
	) {
		this._isFollowupTypeEnabled = subjectId !== SubjectKey.civil;

		this._isNotificationDateEnabled = !(
			subjectId === SubjectKey.administrative &&
			administrationId === AdministrationTypeKey.publicProcurement
		);

		this._isResolutionDateEnabled =
			subjectId === SubjectKey.civil || subjectId === SubjectKey.criminal;

		this._isUndertakenActionsEnabled =
			subjectId === SubjectKey.administrative &&
			administrationId === AdministrationTypeKey.publicProcurement;
	}
}
