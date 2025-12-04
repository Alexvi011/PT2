import { AfterContentInit, Component, inject } from '@angular/core';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { DataGrid } from '@presentation-common/data-grid/data-grid';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { ProfileViewModel } from '@core-modules/profiles/view-models/profile.view-model';

@Component({
	selector: 'app-profile',
	imports: [Skeleton, Breadcrumb, DataGrid],
	providers: [ProfileViewModel],
	templateUrl: './profile.html',
	styleUrl: './profile.css',
})
export class Profile implements AfterContentInit {
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(ProfileViewModel);

	readonly configuration = AppConfiguration;

	constructor() {}

	ngAfterContentInit(): void {
		void this.onQuery();
	}

	async onQuery() {
		await this.viewModel.onGetProfiles();
	}

	async onDelete(id: number) {
		this.spinner.onIsVisible(true);

		const result = await this.viewModel.onDeleteProfile(id);

		if (result) {
			await this.onQuery();
		}

		this.spinner.onIsVisible(false);
	}
}
