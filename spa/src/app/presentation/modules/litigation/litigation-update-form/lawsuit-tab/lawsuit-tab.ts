import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LawsuitTabViewModel } from '@core-modules/litigations/view-models/lawsuit-tab.view-model';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { DateBox } from '@presentation-common/date-box/date-box';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-lawsuit-tab',
	imports: [Skeleton, FormsModule, ButtonConfirm, ComboBox, DateBox],
	providers: [LawsuitTabViewModel],
	templateUrl: './lawsuit-tab.html',
	styleUrl: './lawsuit-tab.css',
})
export class LawsuitTab implements AfterContentInit {
	@Input() litigation: ViLitigationDetail | undefined;

	readonly configuration = AppConfiguration;

	readonly viewModel = inject(LawsuitTabViewModel);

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

		this.viewModel.onSetFieldConfiguration(this.litigation.subjectId);

		// obtener el detalle del juicio
	}

	onSave() {}
}
