import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { CommunicationTypeKey } from '../enums/communication-type.key';
import { InstrumentTypeKey } from '../enums/instrument-type.key';

export class InstrumentFormViewModel {
	readonly configuration = AppConfiguration;

	getCommunicationTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(CommunicationTypeKey);
	}

	getInstrumentTypeOptions(): ViDropdown[] {
		return this.configuration.getDropdownFromEnum(InstrumentTypeKey);
	}
}
