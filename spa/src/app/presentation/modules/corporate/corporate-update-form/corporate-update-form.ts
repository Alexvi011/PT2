import { AfterContentInit, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { NotLoaded } from '@presentation-common/not-loaded/not-loaded';
import { NgbNavModule } from '@ng-bootstrap/ng-bootstrap';
import { RouteResource } from '@shared/routes/route.resource';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { InstrumentUpdateFormViewModel } from '@core-modules/corporates/view-models/instrument-update-form.view-model';
import { DateBox } from '@presentation-common/date-box/date-box';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { GeneralInformationTab } from './general-information-tab/general-information-tab';

@Component({
	selector: 'app-corporate-update-form',
	imports: [
		Skeleton,
		NotLoaded,
		FormsModule,
		NgbNavModule,
		DateBox,
		ComboBox,
		GeneralInformationTab,
	],
	templateUrl: './corporate-update-form.html',
	styleUrl: './corporate-update-form.css',
})
export class CorporateUpdateForm implements AfterContentInit {
	private readonly route = inject(ActivatedRoute);

	readonly viewModel = inject(InstrumentUpdateFormViewModel);

	readonly configuration = AppConfiguration;

	record: any = { subjectId: 3, administrationId: 2 };

	tabs: ViDropdown[] = [];

	tabActiveId = 1;

	get path(): string {
		return RouteResource.path.corporates;
	}
	constructor() {}

	ngAfterContentInit(): void {
		this.viewModel.onGetDropdowns();

		this.viewModel.instrumentId = Number(
			this.route.snapshot.paramMap.get(RouteResource.params.update),
		);

		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		this.record = await this.viewModel.onGetInstrument();

		this.tabs = this.viewModel.getTabs();
	}
}
