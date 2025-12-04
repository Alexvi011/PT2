import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { SubjectKey } from '../enums/subject.key';

export class JudicialActionTabViewModel extends LitigationFormViewModel {
	private _isNotificationDateEnabled: boolean = false;
	get isNotificationDateEnabled(): boolean {
		return this._isNotificationDateEnabled;
	}
	set isNotificationDateEnabled(value: boolean) {
		this._isNotificationDateEnabled = value;
	}

	followups: ViDropdown[] = [];

	constructor() {
		super();
	}

	async onGetDropdowns(): Promise<void> {
		this.followups = this.getFollowUpTypeOptions();
	}

	onSetFieldConfiguration(subjectId: SubjectKey) {
		this._isNotificationDateEnabled =
			subjectId === SubjectKey.labor || subjectId === SubjectKey.civil;
	}
}
