import { OnInit, Component, Input, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { ViInstrumentDetail } from '@core-modules/corporates/views/instrument-detail.view';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { DateBox } from '@presentation-common/date-box/date-box';
import { GeneralInformationTabViewModel } from '@core-modules/corporates/view-models/general-information-tab.view-model';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';

@Component({
	selector: 'app-general-information-tab',
	imports: [Skeleton, FormsModule, ComboBox, DateBox, ButtonConfirm],
	providers: [GeneralInformationTabViewModel],
	templateUrl: './general-information-tab.html',
	styleUrl: './general-information-tab.css',
})
export class GeneralInformationTab implements OnInit {
	@Input() instrument: ViInstrumentDetail | undefined;

	private readonly spinner = inject(SpinnerProvider);

	readonly configuration = AppConfiguration;

	readonly viewModel = inject(GeneralInformationTabViewModel);

	record: any = {};

	constructor() {}

	ngOnInit(): void {
		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		if (!this.instrument) {
			return;
		}

		this.viewModel.onGetDropdowns();

		this.record = await this.viewModel.onGet(this.instrument.id);

		if (this.record) {
			this.viewModel.generalInformationId = this.record.id;
		}
	}

	async onSave() {
		if (!this.instrument) {
			return;
		}

		try {
			this.spinner.onIsVisible(true);

			let itemId: number = 0;

			if (this.viewModel.isCreation) {
				itemId = await this.viewModel.onCreate(
					this.instrument.id,
					this.record,
				);
			}

			if (itemId > 0) {
				this.viewModel.generalInformationId = itemId;
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}
}
