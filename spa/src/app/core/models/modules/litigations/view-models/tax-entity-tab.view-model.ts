import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';

export class TaxEntityTabViewModel extends LitigationFormViewModel {
	taxEntityTypes: ViDropdown[] = [];

	constructor() {
		super();
	}

	async onGetDropdowns(): Promise<void> {
		this.taxEntityTypes = this.getTaxEntityOptions();
	}
}
