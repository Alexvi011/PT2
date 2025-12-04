import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { SubjectKey } from '../enums/subject.key';
import { MateriaType } from '../materia.type';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { ClasificationKey } from '../enums/clasification.key';
import { AdministrationTypeKey } from '../enums/administration-type.key';
import { RequestingAreaKey } from '../enums/requesting-area.key';
import { RiskKey } from '../enums/risk.key';
import { InterventionTypeKey } from '../enums/intervention-type.key';
import { ContractTypeKey } from '../enums/contract-type.key';
import { TaxEntityTypeKey } from '../enums/tax-entity-type.key';
import { JudicialAuthorityKey } from '../enums/judicial-authority.key';
import { FollowUpTypeKey } from '../enums/follow-up-type.key';
import { ResolutionKey } from '../enums/resolution.key';
import { LawsuitType } from '../enums/lawsuit-type.key';
import { DispositionKey } from '../enums/disposition.key';
import { PersonTypeKey } from '../enums/person-type.key';

export class LitigationFormViewModel {
	readonly configuration = AppConfiguration;

	readonly subjectsConfiguration: MateriaType[] = [
		{
			id: SubjectKey.labor,
			tabs: [
				{
					key: 1,
					value: this.configuration.language.tab.identification,
				},
				{ key: 4, value: this.configuration.language.tab.lawsuit },
				{
					key: 5,
					value: this.configuration.language.tab.judicialAction,
				},
				{ key: 6, value: this.configuration.language.tab.remedy },
			],
		},
		{
			id: SubjectKey.civil,
			tabs: [
				{
					key: 1,
					value: this.configuration.language.tab.identification,
				},
				{
					key: 2,
					value: this.configuration.language.tab.taxClientEntity,
				},
				{
					key: 3,
					value: this.configuration.language.tab.procedureJudicial,
				},
				{ key: 4, value: this.configuration.language.tab.lawsuit },
				{
					key: 5,
					value: this.configuration.language.tab.judicialAction,
				},
				{ key: 6, value: this.configuration.language.tab.remedy },
			],
		},
		{
			id: SubjectKey.administrative,
			tabs: [
				{
					key: 1,
					value: this.configuration.language.tab.identification,
				},
				{ key: 2, value: this.configuration.language.tab.taxEntity },
				{
					key: 3,
					value: this.configuration.language.tab.procedureAdmin,
				},
				{ key: 7, value: this.configuration.language.tab.resolution },
				{ key: 4, value: this.configuration.language.tab.lawsuit },
				{
					key: 5,
					value: this.configuration.language.tab.judicialAction,
				},
				{ key: 6, value: this.configuration.language.tab.remedy },
			],
		},
		{
			id: SubjectKey.relief,
			tabs: [
				{
					key: 1,
					value: this.configuration.language.tab.identification,
				},
				{ key: 4, value: this.configuration.language.tab.lawsuit },
				{
					key: 5,
					value: this.configuration.language.tab.judicialAction,
				},
				{ key: 6, value: this.configuration.language.tab.remedy },
			],
		},
		{
			id: SubjectKey.agrarian,
			tabs: [
				{
					key: 1,
					value: this.configuration.language.tab.identification,
				},
				{ key: 4, value: this.configuration.language.tab.lawsuit },
				{
					key: 5,
					value: this.configuration.language.tab.judicialAction,
				},
				{ key: 6, value: this.configuration.language.tab.remedy },
			],
		},
		{
			id: SubjectKey.criminal,
			tabs: [
				{
					key: 1,
					value: this.configuration.language.tab.identification,
				},
				{
					key: 3,
					value: this.configuration.language.tab.procedureSteps,
				},
				{ key: 4, value: this.configuration.language.tab.lawsuit },
				{
					key: 5,
					value: this.configuration.language.tab.judicialAction,
				},
				{ key: 6, value: this.configuration.language.tab.remedy },
			],
		},
	];

	getClasificationOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(ClasificationKey);
	}

	getSubjectOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(SubjectKey);
	}

	getAdministrationOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(AdministrationTypeKey);
	}

	getRequestingAreaOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(RequestingAreaKey);
	}

	getRiskOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(RiskKey);
	}

	getContractTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(ContractTypeKey);
	}

	getInterventionTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(InterventionTypeKey);
	}

	getPersonTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(PersonTypeKey);
	}

	getTaxEntityOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(TaxEntityTypeKey);
	}

	getJudicialAuthorityOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(JudicialAuthorityKey);
	}

	getFollowUpTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(FollowUpTypeKey);
	}

	getResolutionOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(ResolutionKey);
	}

	getLawsuitTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(LawsuitType);
	}

	getDispositionOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(DispositionKey);
	}
}
