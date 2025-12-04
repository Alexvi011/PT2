export interface IdentificationRequest {
	personTypeId: number;
	name: string;
	paternal: string;
	maternal: string;
	requestingAreaId: number;
	number: string;
	amount: number;
	maxAmount: number;
	riskId: number;
	validFrom: Date;
	validTo: Date;
	purpose: string;
	hasAgreement: boolean;
	agreement: string;
	authority: string;
	description: string;
	contractTypeId: number;
	interventionTypeId: number;
	taxEntityId: number;
	responsibleId: number;
}
