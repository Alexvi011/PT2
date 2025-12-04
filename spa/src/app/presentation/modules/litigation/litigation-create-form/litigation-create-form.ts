import { AfterContentInit, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { LitigationCreateFormViewModel } from '@core-modules/litigations/view-models/litigation-create-form.view-model';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { RouteResource } from '@shared/routes/route.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-litigation-create-form',
	imports: [Skeleton, FormsModule, Breadcrumb, ComboBox, ButtonConfirm],
	providers: [LitigationCreateFormViewModel],
	templateUrl: './litigation-create-form.html',
	styleUrl: './litigation-create-form.css',
})
export class LitigationCreateForm implements AfterContentInit {
	private readonly router = inject(Router);
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(LitigationCreateFormViewModel);

	readonly configuration = AppConfiguration;

	record: any = {};

	get path(): string {
		return RouteResource.path.litigations;
	}

	constructor() {}

	ngAfterContentInit(): void {
		this.viewModel.onGetDropdowns();
	}

	async onSave(): Promise<void> {
		try {
			this.spinner.onIsVisible(true);

			const itemId = await this.viewModel.onCreateLitigation(this.record);

			if (itemId > 0) {
				this.onNavigate(itemId);
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}

	onDeleteAdministrationId() {
		delete this.record['administrationId'];
	}

	onNavigate(litigationId: number): void {
		if (litigationId <= 0) {
			this.router.navigate([this.path]);
		} else {
			this.router.navigate([this.path, litigationId]);
		}
	}
}
