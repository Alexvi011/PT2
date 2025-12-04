import { ViShared } from '@core-modules/shared/views/shared.view';

export interface ViGeneralInformationDetail extends ViShared {
	instrumentTypeId: number;
	instrumentType: string;
	instrumentName: string;
	dateSignature: Date;
	initialValidity: Date;
	finalValidity: Date;
	earlyTermination: boolean;
	endDate: Date;
}
