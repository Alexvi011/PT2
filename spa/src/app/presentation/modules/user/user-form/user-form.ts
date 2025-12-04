import { Component, inject, AfterContentInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { RouteResource } from '@shared/routes/route.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { UserFormViewModel } from '@core-modules/users/view-models/user-form.view-model';

@Component({
	selector: 'app-user-form',
	imports: [Skeleton, FormsModule, Breadcrumb, ComboBox, ButtonConfirm],
	providers: [UserFormViewModel],
	templateUrl: './user-form.html',
	styleUrl: './user-form.css',
})
export class UserForm implements AfterContentInit {
	private readonly router = inject(Router);
	private readonly route = inject(ActivatedRoute);
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(UserFormViewModel);

	readonly configuration = AppConfiguration;

	record: any = {};

	get path(): string {
		return RouteResource.path.users;
	}

	constructor() {}

	ngAfterContentInit(): void {
		this.viewModel.userId = Number(
			this.route.snapshot.paramMap.get(RouteResource.params.update),
		);

		void this.viewModel.onGetDropdowns();

		if (!this.viewModel.isCreation) {
			void this.onGetDetail();
		}
	}

	private async onGetDetail(): Promise<void> {
		this.record = await this.viewModel.onGetUser();
	}

	async onSave(): Promise<void> {
		try {
			this.spinner.onIsVisible(true);

			let itemId: number = 0;

			if (this.viewModel.isCreation) {
				itemId = await this.viewModel.onCreateUser(this.record);
			}

			if (!this.viewModel.isCreation) {
				const itemUpdated = await this.viewModel.onUpdateUser(
					this.record,
				);

				if (itemUpdated) {
					itemId = this.viewModel.userId;
				}
			}

			if (itemId > 0) {
				this.onNavigate();
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}

	onNavigate(): void {
		this.router.navigate([this.path]);
	}

	async onValidateEmployee(): Promise<void> {
		this.record = await this.viewModel.onValidateEmployee(
			this.record.employee,
		);
	}

	onChangeEmployee(): void {
		this.record = {
			employee: this.record.employee,
			fullname: undefined,
			username: undefined,
			profileId: undefined,
			dependencyId: undefined,
		};

		this.viewModel.isUserValid = false;
	}
}
