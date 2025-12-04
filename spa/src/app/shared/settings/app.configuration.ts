import { Injectable } from '@angular/core';
import { EsMX } from '@assets/i18n/es-MX';
import { environment } from '@env/environment';
import { AppSettings } from './app.settings';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ClasificationKey } from '@core-modules/litigations/enums/clasification.key';
import { LitigationStatusKey } from '@core-modules/litigations/enums/litigations-status.key';
import { SubjectKey } from '@core-modules/litigations/enums/subject.key';
import { AdministrationTypeKey } from '@core-modules/litigations/enums/administration-type.key';
import { RequestingAreaKey } from '@core-modules/litigations/enums/requesting-area.key';
import { RiskKey } from '@core-modules/litigations/enums/risk.key';
import { ContractTypeKey } from '@core-modules/litigations/enums/contract-type.key';
import { InterventionTypeKey } from '@core-modules/litigations/enums/intervention-type.key';
import { TaxEntityTypeKey } from '@core-modules/litigations/enums/tax-entity-type.key';
import { UnidadesAdministrativasKey } from '@core-modules/users/enums/unidades-administrativas.key';
import { CommunicationTypeKey } from '@core-modules/corporates/enums/communication-type.key';
import { InstrumentTypeKey } from '@core-modules/corporates/enums/instrument-type.key';
import { JudicialAuthorityKey } from '@core-modules/litigations/enums/judicial-authority.key';
import { FollowUpTypeKey } from '@core-modules/litigations/enums/follow-up-type.key';
import { ResolutionKey } from '@core-modules/litigations/enums/resolution.key';
import { DispositionKey } from '@core-modules/litigations/enums/disposition.key';
import { LawsuitType } from '@core-modules/litigations/enums/lawsuit-type.key';
import { PersonTypeKey } from '@core-modules/litigations/enums/person-type.key';

@Injectable({ providedIn: 'root' })
export class AppConfiguration {
	static get language() {
		return EsMX;
	}

	static get env() {
		return environment;
	}

	static get settings() {
		return AppSettings;
	}

	static buildId(...args: any[]) {
		return args.join('_');
	}

	static getDropdownFromEnum(enumerable: any): ViDropdown[] {
		let items: ViDropdown[] = [];

		const keys: string[] = Object.keys(enumerable);

		for (let i = 0; i < keys.length / 2; i++) {
			const key = Number(keys[i]);
			const value = this.getValue(enumerable, key);

			items.push({ key, value });
		}

		return items;
	}

	private static getValue(enumerable: any, key: number) {
		switch (enumerable) {
			case UnidadesAdministrativasKey: {
				switch (key) {
					case UnidadesAdministrativasKey.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case ClasificationKey: {
				switch (key) {
					case ClasificationKey.contingentLiability:
						return 'Pasivo contingente';
					case ClasificationKey.accountsReceivable:
						return 'Cuentas por cobrar';
					default:
						return '';
				}
			}

			case LitigationStatusKey: {
				switch (key) {
					case LitigationStatusKey.active:
						return 'Activo';
					case LitigationStatusKey.concluded:
						return 'Concluido';
					case LitigationStatusKey.cancelled:
						return 'Cancelado';
					default:
						return '';
				}
			}

			case SubjectKey: {
				switch (key) {
					case SubjectKey.labor:
						return 'Laboral';
					case SubjectKey.civil:
						return 'Civil / Mercantil';
					case SubjectKey.administrative:
						return 'Administrativo';
					case SubjectKey.relief:
						return 'Amparo';
					case SubjectKey.agrarian:
						return 'Agrario';
					case SubjectKey.criminal:
						return 'Penal';
					default:
						return '';
				}
			}

			case AdministrationTypeKey: {
				switch (key) {
					case AdministrationTypeKey.publicProcurement:
						return 'Contrataciones públicas';
					case AdministrationTypeKey.administrativeProcedures:
						return 'Procedimientos administrativos';
					default:
						return '';
				}
			}

			case RequestingAreaKey: {
				switch (key) {
					case RequestingAreaKey.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case RiskKey: {
				switch (key) {
					case RiskKey.high:
						return 'Alto';
					case RiskKey.medium:
						return 'Medio';
					case RiskKey.low:
						return 'Bajo';
					default:
						return '';
				}
			}

			case ContractTypeKey: {
				switch (key) {
					case ContractTypeKey.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case InterventionTypeKey: {
				switch (key) {
					case InterventionTypeKey.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case PersonTypeKey: {
				switch (key) {
					case PersonTypeKey.internal:
						return 'Interna';
					case PersonTypeKey.external:
						return 'Externa';
					default:
						return '';
				}
			}

			case TaxEntityTypeKey: {
				switch (key) {
					case TaxEntityTypeKey.natural:
						return 'Persona física';
					case TaxEntityTypeKey.corporate:
						return 'Persona moral';
					default:
						return '';
				}
			}

			case CommunicationTypeKey: {
				switch (key) {
					case CommunicationTypeKey.officer:
						return 'Oficio';
					case CommunicationTypeKey.mail:
						return 'Correo electrónico';
					case CommunicationTypeKey.another:
					default:
						return '';
				}
			}

			case JudicialAuthorityKey: {
				switch (key) {
					case JudicialAuthorityKey.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case FollowUpTypeKey: {
				switch (key) {
					case FollowUpTypeKey.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case DispositionKey: {
				switch (key) {
					case DispositionKey.positive:
						return 'Favorable';
					case DispositionKey.negative:
						return 'Desfavorable';
					default:
						return '';
				}
			}

			case LawsuitType: {
				switch (key) {
					case LawsuitType.option:
						return 'Pendiente de definir el catálogo';
					default:
						return '';
				}
			}

			case ResolutionKey: {
				switch (key) {
					case ResolutionKey.conciliation:
						return 'Conciliación';
					case ResolutionKey.withoutConciliation:
						return 'Sin conciliación';
					case ResolutionKey.agreement:
						return 'Convenio';
					case ResolutionKey.rescission:
						return 'Rescisión';
					case ResolutionKey.notRescission:
						return 'No rescindir';
					case ResolutionKey.nullity:
						return 'Nulidad';
					case ResolutionKey.reinstatement:
						return 'Reposición';
					case ResolutionKey.paymentRequest:
						return 'Requerimiento de pago';
					case ResolutionKey.termination:
						return 'Terminación';
					case ResolutionKey.Validity:
						return 'Validez';
					case ResolutionKey.Other:
						return 'Otro';
					default:
						return '';
				}
			}

			case InstrumentTypeKey: {
				switch (key) {
					case InstrumentTypeKey.contract:
						return 'Contrato';
					case InstrumentTypeKey.agreement:
						return 'Convenio';
					case InstrumentTypeKey.minutes:
						return 'Acta';
					case InstrumentTypeKey.another:
						return 'Otro';
					default:
						return '';
				}
			}

			default:
				return '';
		}
	}
}
