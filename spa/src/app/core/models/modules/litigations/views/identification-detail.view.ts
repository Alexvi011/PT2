import { ViShared } from '@core-modules/shared/views/shared.view';

export interface ViIdentificationDetail extends ViShared {
	personTypeId: number;
	personType: string;
	name: string;
	paternal: string;
	maternal: string;
	requestingAreaId: number;
	requestingArea: string;
	number: string;
	amount: number;
	maxAmount: number;
	riskId: number;
	risk: string;
	validFrom: Date;
	validTo: Date;
	purpose: string;
	hasAgreement: boolean;
	agreement: string;
	authority: string;
	description: string;
	contractTypeId: number;
	contractType: string;
	interventionTypeId: number;
	interventionType: string;
	taxEntityId: number;
	taxEntity: string;
	responsibleId: number;
	responsible: string;
}
