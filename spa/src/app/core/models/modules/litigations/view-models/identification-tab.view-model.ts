import { inject } from '@angular/core';
import { FunctionType } from '@core-layout/menu/function.type';
import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ClasificationKey } from '../enums/clasification.key';
import { SubjectKey } from '../enums/subject.key';
import { AdministrationTypeKey } from '../enums/administration-type.key';
import { DropdownUsersUseCase } from '@core-use-cases/users/dropdown-users.use-case';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { IdentificationRequest } from '../requests/identification.request';
import { CreateIdentificationUseCase } from '@core-use-cases/litigations/create-identification.use-case';
import { GetIdentificationUseCase } from '@core-use-cases/litigations/get-identification.use-case';
import { ViIdentificationDetail } from '../views/identification-detail.view';
import { UpdateIdentificationUseCase } from '@core-use-cases/litigations/update-identification.use-case';

export class IdentificationTabViewModel extends LitigationFormViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly permission: FunctionType;

	private readonly getUsers = inject(DropdownUsersUseCase);
	private readonly getIdentification = inject(GetIdentificationUseCase);
	private readonly createIdentification = inject(CreateIdentificationUseCase);
	private readonly updateIdentification = inject(UpdateIdentificationUseCase);

	private _identificationId: number = 0;
	get identificationId(): number {
		return this._identificationId;
	}
	set identificationId(value: number) {
		this._identificationId = value;
	}

	get isCreation(): boolean {
		return this._identificationId === 0;
	}

	private _isEmployeeEnabled: boolean = false;
	get isEmployeeEnabled(): boolean {
		return this._isEmployeeEnabled;
	}
	set isEmployeeEnabled(value: boolean) {
		this._isEmployeeEnabled = value;
	}

	private _isRequestingAreaIdEnabled: boolean = false;
	get isRequestingAreaIdEnabled(): boolean {
		return this._isRequestingAreaIdEnabled;
	}
	set isRequestingAreaIdEnabled(value: boolean) {
		this._isRequestingAreaIdEnabled = value;
	}

	private _isNumberEnabled: boolean = false;
	get isNumberEnabled(): boolean {
		return this._isNumberEnabled;
	}
	set isNumberEnabled(value: boolean) {
		this._isNumberEnabled = value;
	}

	private _isMaxAmountEnabled: boolean = false;
	get isMaxAmountEnabled(): boolean {
		return this._isMaxAmountEnabled;
	}
	set isMaxAmountEnabled(value: boolean) {
		this._isMaxAmountEnabled = value;
	}

	private _isRiskIdEnabled: boolean = false;
	get isRiskIdEnabled(): boolean {
		return this._isRiskIdEnabled;
	}
	set isRiskIdEnabled(value: boolean) {
		this._isRiskIdEnabled = value;
	}

	private _isValidEnabled: boolean = false;
	get isValidEnabled(): boolean {
		return this._isValidEnabled;
	}
	set isValidEnabled(value: boolean) {
		this._isValidEnabled = value;
	}

	private _isPurposeEnabled: boolean = false;
	get isPurposeEnabled(): boolean {
		return this._isPurposeEnabled;
	}
	set isPurposeEnabled(value: boolean) {
		this._isPurposeEnabled = value;
	}

	private _isAgreementEnabled: boolean = false;
	get isAgreementEnabled(): boolean {
		return this._isAgreementEnabled;
	}
	set isAgreementEnabled(value: boolean) {
		this._isAgreementEnabled = value;
	}

	private _isAuthorityEnabled: boolean = false;
	get isAuthorityEnabled(): boolean {
		return this._isAuthorityEnabled;
	}
	set isAuthorityEnabled(value: boolean) {
		this._isAuthorityEnabled = value;
	}

	private _isDescriptionEnabled: boolean = false;
	get isDescriptionEnabled(): boolean {
		return this._isDescriptionEnabled;
	}
	set isDescriptionEnabled(value: boolean) {
		this._isDescriptionEnabled = value;
	}

	private _isContractTypeIdEnabled: boolean = false;
	get isContractTypeIdEnabled(): boolean {
		return this._isContractTypeIdEnabled;
	}
	set isContractTypeIdEnabled(value: boolean) {
		this._isContractTypeIdEnabled = value;
	}

	private _isInterventionTypeIdEnabled: boolean = false;
	get isInterventionTypeIdEnabled(): boolean {
		return this._isInterventionTypeIdEnabled;
	}
	set isInterventionTypeIdEnabled(value: boolean) {
		this._isInterventionTypeIdEnabled = value;
	}

	private _isTaxEntityIdEnabled: boolean = false;
	get isTaxEntityIdEnabled(): boolean {
		return this._isTaxEntityIdEnabled;
	}
	set isTaxEntityIdEnabled(value: boolean) {
		this._isTaxEntityIdEnabled = value;
	}

	private _amountLabel: string = '';
	get amountLabel(): string {
		return this._amountLabel;
	}
	set amountLabel(value: string) {
		this._amountLabel = value;
	}

	private _descriptionLabel: string = '';
	get descriptionLabel(): string {
		return this._descriptionLabel;
	}
	set descriptionLabel(value: string) {
		this._descriptionLabel = value;
	}

	private _taxEntityLabel: string = '';
	get taxEntityLabel(): string {
		return this._taxEntityLabel;
	}
	set taxEntityLabel(value: string) {
		this._taxEntityLabel = value;
	}

	risks: ViDropdown[] = [];
	requestingAreas: ViDropdown[] = [];
	contractTypes: ViDropdown[] = [];
	interventionTypes: ViDropdown[] = [];
	personTypes: ViDropdown[] = [];

	responsibles: ViDropdown[] = [];
	taxEntities: ViDropdown[] = [];

	constructor() {
		super();

		this.permission = this.access.getPermissions(ScreenKey.litigation);
	}

	async onGetDropdowns(): Promise<void> {
		this.risks = this.getRiskOptions();

		this.requestingAreas = this.getRequestingAreaOptions();

		this.contractTypes = this.getContractTypeOptions();

		this.interventionTypes = this.getInterventionTypeOptions();

		this.personTypes = this.getPersonTypeOptions();

		this.responsibles = await this.getUsers.execute();

		// adm persona fiscal (taxEntities) API
	}

	onSetFieldConfiguration(
		clasificationId: ClasificationKey,
		subjectId: SubjectKey,
		administrationId: AdministrationTypeKey,
	) {
		this.onSetLabels(subjectId, administrationId);

		this._isEmployeeEnabled = subjectId === SubjectKey.labor;
		this._isRequestingAreaIdEnabled =
			subjectId === SubjectKey.civil ||
			subjectId === SubjectKey.administrative;
		this._isNumberEnabled = subjectId !== SubjectKey.labor;
		this._isMaxAmountEnabled =
			subjectId === SubjectKey.administrative &&
			administrationId == AdministrationTypeKey.publicProcurement;
		this._isRiskIdEnabled =
			clasificationId === ClasificationKey.contingentLiability &&
			!(
				(subjectId === SubjectKey.administrative &&
					administrationId ==
						AdministrationTypeKey.publicProcurement) ||
				subjectId === SubjectKey.criminal
			);
		this._isValidEnabled =
			subjectId === SubjectKey.civil ||
			(subjectId === SubjectKey.administrative &&
				administrationId == AdministrationTypeKey.publicProcurement);
		this._isPurposeEnabled =
			subjectId === SubjectKey.civil ||
			subjectId === SubjectKey.administrative;
		this._isAgreementEnabled =
			subjectId === SubjectKey.civil ||
			subjectId === SubjectKey.administrative;
		this._isAuthorityEnabled =
			subjectId === SubjectKey.relief ||
			subjectId === SubjectKey.agrarian ||
			subjectId === SubjectKey.criminal ||
			(subjectId === SubjectKey.administrative &&
				administrationId ==
					AdministrationTypeKey.administrativeProcedures);
		this._isDescriptionEnabled =
			subjectId === SubjectKey.relief ||
			(subjectId === SubjectKey.administrative &&
				administrationId ==
					AdministrationTypeKey.administrativeProcedures);
		this._isContractTypeIdEnabled =
			subjectId === SubjectKey.administrative &&
			administrationId == AdministrationTypeKey.publicProcurement;
		this._isInterventionTypeIdEnabled =
			subjectId === SubjectKey.administrative &&
			administrationId == AdministrationTypeKey.publicProcurement;
		this._isTaxEntityIdEnabled =
			subjectId === SubjectKey.relief ||
			subjectId === SubjectKey.agrarian ||
			subjectId === SubjectKey.criminal;
	}

	private onSetLabels(
		subjectId: SubjectKey,
		administrationId: AdministrationTypeKey,
	) {
		this._amountLabel = this.configuration.language.label.amount;

		switch (subjectId) {
			case SubjectKey.administrative:
				switch (administrationId) {
					case AdministrationTypeKey.publicProcurement:
						this._amountLabel =
							this.configuration.language.label.minAmount;
						break;

					case AdministrationTypeKey.administrativeProcedures:
						this._descriptionLabel =
							this.configuration.language.label.procedureType;
						break;
				}
				break;

			case SubjectKey.relief:
				this._taxEntityLabel =
					this.configuration.language.label.complainant;
				this._descriptionLabel =
					this.configuration.language.label.challengedAct;
				break;

			case SubjectKey.agrarian:
				this._taxEntityLabel = this.configuration.language.label.actor;
				break;

			case SubjectKey.criminal:
				this._taxEntityLabel =
					this.configuration.language.label.allegedOffender;
				break;
		}
	}

	async onGetIdentification(
		litigationId: number,
	): Promise<ViIdentificationDetail | undefined> {
		if (!this.permission.detail) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return undefined;
		}

		return this.getIdentification.execute(litigationId);
	}

	async onCreateIdentification(
		litigationId: number,
		request: IdentificationRequest,
	): Promise<number> {
		if (!this.permission.create) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return 0;
		}

		return this.createIdentification.execute(litigationId, request);
	}

	async onUpdateIdentification(
		litigationId: number,
		request: IdentificationRequest,
	): Promise<boolean> {
		if (!this.permission.update) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return false;
		}

		return this.updateIdentification.execute(
			litigationId,
			this._identificationId,
			request,
		);
	}
}
