import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { SubjectKey } from '../enums/subject.key';

export class LawsuitTabViewModel extends LitigationFormViewModel {
	private _isNumberEnabled: boolean = false;
	get isNumberEnabled(): boolean {
		return this._isNumberEnabled;
	}
	set isNumberEnabled(value: boolean) {
		this._isNumberEnabled = value;
	}

	private _isJudicialAuthorityEnabled: boolean = false;
	get isJudicialAuthorityEnabled(): boolean {
		return this._isJudicialAuthorityEnabled;
	}
	set isJudicialAuthorityEnabled(value: boolean) {
		this._isJudicialAuthorityEnabled = value;
	}

	private _isLawsuitTypeEnabled: boolean = false;
	get isLawsuitTypeEnabled(): boolean {
		return this._isLawsuitTypeEnabled;
	}
	set isLawsuitTypeEnabled(value: boolean) {
		this._isLawsuitTypeEnabled = value;
	}

	judicialAuthorities: ViDropdown[] = [];
	lawsuitTypes: ViDropdown[] = [];
	dispositions: ViDropdown[] = [];

	constructor() {
		super();
	}

	async onGetDropdowns(): Promise<void> {
		this.judicialAuthorities = this.getJudicialAuthorityOptions();
		this.lawsuitTypes = this.getLawsuitTypeOptions();
		this.dispositions = this.getDispositionOptions();
	}

	onSetFieldConfiguration(subjectId: SubjectKey) {
		this._isNumberEnabled = subjectId <= SubjectKey.administrative;
		this._isJudicialAuthorityEnabled =
			subjectId <= SubjectKey.administrative;
		this._isLawsuitTypeEnabled = subjectId !== SubjectKey.relief;
	}
}
