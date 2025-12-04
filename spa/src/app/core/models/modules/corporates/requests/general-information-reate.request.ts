import { InstrumentTypeKey } from '../enums/instrument-type.key';

export interface CreateGeneralInformationRequest {
	instrumentTypeId: InstrumentTypeKey;
	instrumentName: string;
	dateSignature: Date;
	initialValidity: Date;
	finalValidity: Date;
	earlyTermination: boolean;
	endDate: Date;
}
