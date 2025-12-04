import { AfterContentInit, Component, inject } from '@angular/core';
import { NotLoaded } from '@presentation-common/not-loaded/not-loaded';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { DataGrid } from '@presentation-common/data-grid/data-grid';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { InstrumentViewModel } from '@core-modules/corporates/view-models/instrument.view-model';

@Component({
	selector: 'app-corporate',
	imports: [Skeleton, NotLoaded, Breadcrumb, DataGrid],
	templateUrl: './corporate.html',
	styleUrl: './corporate.css',
})
export class Corporate implements AfterContentInit {
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(InstrumentViewModel);

	constructor() {}

	ngAfterContentInit(): void {
		void this.onQuery();
	}

	async onQuery() {
		await this.viewModel.onGetInstruments();
	}

	async onDelete(id: number) {
		this.spinner.onIsVisible(true);

		const result = await this.viewModel.onDeleteInstrument(id);

		if (result) {
			await this.onQuery();
		}

		this.spinner.onIsVisible(false);
	}
}
