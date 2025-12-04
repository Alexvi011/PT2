import { LitigationFormViewModel } from './litigation-form.view-model';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';

export class ResolutionTabViewModel extends LitigationFormViewModel {
	resolutions: ViDropdown[] = [];

	constructor() {
		super();
	}

	async onGetDropdowns(): Promise<void> {
		this.resolutions = this.getResolutionOptions();
	}
}
