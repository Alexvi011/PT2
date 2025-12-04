import { AfterContentInit, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { NotLoaded } from '@presentation-common/not-loaded/not-loaded';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { RouteResource } from '@shared/routes/route.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { InstrumentCreateFormViewModel } from '@core-modules/corporates/view-models/instrument-create-form.view-model';
import { DateBox } from '@presentation-common/date-box/date-box';
import { FileBox } from '@presentation-common/file-box/file-box';

@Component({
	selector: 'app-corporate-create-form',
	imports: [
		Skeleton,
		NotLoaded,
		FormsModule,
		Breadcrumb,
		ComboBox,
		ButtonConfirm,
		DateBox,
		FileBox,
	],
	templateUrl: './corporate-create-form.html',
	styleUrl: './corporate-create-form.css',
})
export class CorporateCreateForm implements AfterContentInit {
	private readonly router = inject(Router);
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(InstrumentCreateFormViewModel);

	readonly configuration = AppConfiguration;

	record: any = {};

	get path(): string {
		return RouteResource.path.corporates;
	}

	constructor() {}

	ngAfterContentInit(): void {
		this.viewModel.onGetDropdowns();
	}

	async onSave(): Promise<void> {
		try {
			this.spinner.onIsVisible(true);

			const itemId = await this.viewModel.onCreateInstrument(this.record);

			if (itemId > 0) {
				this.onNavigate(itemId);
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}

	onDeleteAdministrationId() {
		delete this.record['instrumentId'];
	}

	onNavigate(instrumentId: number): void {
		if (instrumentId <= 0) {
			this.router.navigate([this.path]);
		} else {
			this.router.navigate([this.path, instrumentId]);
		}
	}
}
