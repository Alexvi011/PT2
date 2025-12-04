import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { ProcedureTabViewModel } from '@core-modules/litigations/view-models/procedure-tab.view-model';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { DateBox } from '@presentation-common/date-box/date-box';
import { TimeBox } from '@presentation-common/time-box/time-box';
import { DatePipe } from '@angular/common';

@Component({
	selector: 'app-procedure-tab',
	imports: [
		Skeleton,
		FormsModule,
		NgbAccordionModule,
		ButtonConfirm,
		ComboBox,
		DateBox,
		TimeBox,
		DatePipe,
	],
	providers: [ProcedureTabViewModel],
	templateUrl: './procedure-tab.html',
	styleUrl: './procedure-tab.css',
})
export class ProcedureTab implements AfterContentInit {
	@Input() litigation: ViLitigationDetail | undefined;

	readonly configuration = AppConfiguration;

	readonly viewModel = inject(ProcedureTabViewModel);

	detail: any[] = [
		{
			id: 1,
			followupType: 'Tipo de seguimiento',
			followupDate: new Date(),
			notificationDate: new Date(),
			resolutionDate: new Date(),
			undertakenActions:
				'Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.',
		},
	];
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

		this.viewModel.onSetFieldConfiguration(
			this.litigation.subjectId,
			this.litigation.administrationId,
		);

		// obtener el detalle de los procedimientos
	}

	onSave() {}

	onCancel() {
		this.record = {};
		this.showForm = false;
	}
}
