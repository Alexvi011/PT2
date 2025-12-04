import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { IdentificationTabViewModel } from '@core-modules/litigations/view-models/identification-tab.view-model';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { ViIdentificationDetail } from '@core-modules/litigations/views/identification-detail.view';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { DateBox } from '@presentation-common/date-box/date-box';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-identification-tab',
	imports: [Skeleton, FormsModule, ButtonConfirm, ComboBox, DateBox],
	providers: [IdentificationTabViewModel],
	templateUrl: './identification-tab.html',
	styleUrl: './identification-tab.css',
})
export class IdentificationTab implements AfterContentInit {
	@Input() litigation: ViLitigationDetail | undefined;

	private readonly spinner = inject(SpinnerProvider);
	readonly viewModel = inject(IdentificationTabViewModel);

	readonly configuration = AppConfiguration;

	record: any = {};

	constructor() {}

	ngAfterContentInit(): void {
		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		if (!this.litigation) {
			return;
		}

		await this.viewModel.onGetDropdowns();

		this.viewModel.onSetFieldConfiguration(
			this.litigation.clasificationId,
			this.litigation.subjectId,
			this.litigation.administrationId,
		);

		const detail: ViIdentificationDetail | undefined =
			await this.viewModel.onGetIdentification(this.litigation.id);

		if (detail) {
			this.viewModel.identificationId = detail.id;
			this.record = detail;
		}
	}

	async onSave(): Promise<void> {
		if (!this.litigation) {
			return;
		}

		try {
			this.spinner.onIsVisible(true);

			if (this.viewModel.isCreation) {
				const itemId = await this.viewModel.onCreateIdentification(
					this.litigation.id,
					this.record,
				);

				if (itemId > 0) {
					this.viewModel.identificationId = itemId;
				}
			}

			if (!this.viewModel.isCreation) {
				await this.viewModel.onUpdateIdentification(
					this.litigation.id,
					this.record,
				);
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}
}
