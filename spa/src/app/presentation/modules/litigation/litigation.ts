import { AfterContentInit, Component, inject } from '@angular/core';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { DataGrid } from '@presentation-common/data-grid/data-grid';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { LitigationViewModel } from '@core-modules/litigations/view-models/litigation.view-model';

@Component({
	selector: 'app-litigation',
	imports: [Skeleton, Breadcrumb, DataGrid],
	providers: [LitigationViewModel],
	templateUrl: './litigation.html',
	styleUrl: './litigation.css',
})
export class Litigation implements AfterContentInit {
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(LitigationViewModel);

	constructor() {}

	ngAfterContentInit(): void {
		void this.onQuery();
	}

	async onQuery() {
		await this.viewModel.onGetLitigations();
	}

	async onDelete(id: number) {
		this.spinner.onIsVisible(true);

		const result = await this.viewModel.onDeleteLitigation(id);

		if (result) {
			await this.onQuery();
		}

		this.spinner.onIsVisible(false);
	}
}
