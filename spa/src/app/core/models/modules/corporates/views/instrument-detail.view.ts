import { ViShared } from '../../shared/views/shared.view';

export interface ViInstrumentDetail extends ViShared {
	name: string;
	paternalSurname: string;
	maternalSurname: string;
	moralPerson: string;
	socialReason: string;
	requestDate: string;
	communicationType: string;
	communicationTypeId: number;
}
