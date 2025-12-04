import { AfterContentInit, Component, inject } from '@angular/core';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { DataGrid } from '@presentation-common/data-grid/data-grid';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { UserViewModel } from '@core-modules/users/view-models/user.view-model';

@Component({
	selector: 'app-user',
	imports: [Skeleton, Breadcrumb, DataGrid],
	providers: [UserViewModel],
	templateUrl: './user.html',
	styleUrl: './user.css',
})
export class User implements AfterContentInit {
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(UserViewModel);

	readonly configuration = AppConfiguration;

	constructor() {}

	ngAfterContentInit(): void {
		void this.onQuery();
	}

	async onQuery() {
		await this.viewModel.onGetUsers();
	}

	async onDelete(id: number) {
		this.spinner.onIsVisible(true);

		const result = await this.viewModel.onDeleteUser(id);

		if (result) {
			await this.onQuery();
		}

		this.spinner.onIsVisible(false);
	}
}
