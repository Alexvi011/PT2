import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { RemedyTabViewModel } from '@core-modules/litigations/view-models/remedy-tab.view-model';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { DateBox } from '@presentation-common/date-box/date-box';
import { DatePipe } from '@angular/common';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { ViRemedyDetail } from '@core-modules/litigations/views/remedy-detail.view';

@Component({
	selector: 'app-remedy-tab',
	imports: [
		Skeleton,
		FormsModule,
		NgbAccordionModule,
		ButtonConfirm,
		ComboBox,
		DateBox,
		DatePipe,
	],
	providers: [RemedyTabViewModel],
	templateUrl: './remedy-tab.html',
	styleUrl: './remedy-tab.css',
})
export class RemedyTab implements AfterContentInit {
	@Input() litigation: ViLitigationDetail | undefined;

	private readonly spinner = inject(SpinnerProvider);
	readonly configuration = AppConfiguration;

	readonly viewModel = inject(RemedyTabViewModel);

	detail: ViRemedyDetail[] = [];
	record: any = {};

	showForm: boolean = false;

	constructor() {}

	ngAfterContentInit(): void {
		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		if (!this.litigation) {
			return;
		}

		this.viewModel.onGetDropdowns();

		await this.onGetRemedies(this.litigation.id);
	}

	private async onGetRemedies(litigationId: number): Promise<void> {
		this.detail = await this.viewModel.onGetRemedies(litigationId);
	}

	async onSave(): Promise<void> {
		if (!this.litigation) {
			return;
		}

		try {
			this.spinner.onIsVisible(true);

			const itemId = await this.viewModel.onCreateRemedy(
				this.litigation.id,
				this.record,
			);

			if (itemId > 0) {
				this.onCancel();
				await this.onGetRemedies(this.litigation.id);
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}

	onCancel() {
		this.record = {};
		this.showForm = false;
	}
}
