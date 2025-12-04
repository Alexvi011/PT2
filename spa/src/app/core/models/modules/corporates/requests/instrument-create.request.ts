import { CommunicationTypeKey } from '../enums/communication-type.key';

export interface CreateInstrumentRequest {
	name: string;
	paternalSurname: string;
	maternalSurname: string;
	moralityPerson: boolean;
	socialReason: string;
	date: Date;
	evidenceFile: string;
	communicationTypeId: CommunicationTypeKey;
}
