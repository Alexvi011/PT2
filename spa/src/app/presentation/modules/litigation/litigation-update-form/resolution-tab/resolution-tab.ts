import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { ResolutionTabViewModel } from '@core-modules/litigations/view-models/resolution-tab.view-model';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { DateBox } from '@presentation-common/date-box/date-box';
import { TimeBox } from '@presentation-common/time-box/time-box';
import { DatePipe } from '@angular/common';

@Component({
	selector: 'app-resolution-tab',
	imports: [
		Skeleton,
		FormsModule,
		ButtonConfirm,
		ComboBox,
		DateBox,
		TimeBox,
		DatePipe,
	],
	providers: [ResolutionTabViewModel],
	templateUrl: './resolution-tab.html',
	styleUrl: './resolution-tab.css',
})
export class ResolutionTab implements AfterContentInit {
	@Input() litigation: ViLitigationDetail | undefined;

	readonly configuration = AppConfiguration;

	readonly viewModel = inject(ResolutionTabViewModel);

	detail: any = {
		resolution: 'Otro',
		notificationDate: new Date(),
	};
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

		await this.viewModel.onGetDropdowns();

		// obtener el detalle de la resolución
	}

	onSave() {}

	onCancel() {
		this.record = {};
		this.showForm = false;
	}
}
