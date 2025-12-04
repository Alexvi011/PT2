import { AfterContentInit, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { FunctionKey } from '@core-layout/menu/enums/function.key';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { RouteResource } from '@shared/routes/route.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { ProfileAccessRequest } from '@core-modules/profiles/requests/profile-access.request';
import { ProfileFormViewModel } from '@core-modules/profiles/view-models/profile-form.view-model';

@Component({
	selector: 'app-profile-form',
	imports: [Skeleton, FormsModule, Breadcrumb, ButtonConfirm],
	providers: [ProfileFormViewModel],
	templateUrl: './profile-form.html',
	styleUrl: './profile-form.css',
})
export class ProfileForm implements AfterContentInit {
	private readonly router = inject(Router);
	private readonly route = inject(ActivatedRoute);
	private readonly spinner = inject(SpinnerProvider);

	readonly viewModel = inject(ProfileFormViewModel);

	readonly configuration = AppConfiguration;

	record: any = {};

	get path(): string {
		return RouteResource.path.profiles;
	}

	constructor() {}

	ngAfterContentInit(): void {
		this.viewModel.profileId = Number(
			this.route.snapshot.paramMap.get(RouteResource.params.update),
		);

		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		this.record = await this.viewModel.onGetProfile();
	}

	async onSave() {
		try {
			this.spinner.onIsVisible(true);

			this.record.access = this.readAccess();

			let itemId: number = 0;

			if (this.viewModel.isCreation) {
				itemId = await this.viewModel.onCreateProfile(this.record);
			}

			if (!this.viewModel.isCreation) {
				const itemUpdated = await this.viewModel.onUpdateProfile(
					this.record,
				);

				if (itemUpdated) {
					itemId = this.viewModel.profileId;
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

	private readAccess() {
		let access: ProfileAccessRequest[] = [];

		const checks: HTMLInputElement[] = this.getInputs('profile-access');

		for (const check of checks) {
			if (!check.checked) {
				continue;
			}

			const code: string = check.id
				.replace('axisx_', '')
				.replace('_axisy_', '.');

			const config: string[] = code.split('.');

			access.push({
				screenId: Number(config[0]),
				functionId: Number(config[1]),
			});
		}

		return access;
	}

	onMatrixChange() {
		const state: boolean = this.getInput('axises').checked;

		for (let i = 1; i <= FunctionKey.delete; i++) {
			const axisY: HTMLInputElement = this.getInput('axisy_' + i);

			axisY.checked = state;

			this.onAxisYChange(i);
		}

		this.getInput('axises').checked = state;
	}

	onAxisYChange(axisyId: number) {
		let axisy: string = 'axisy_' + axisyId;

		let state: boolean = this.getInput(axisy).checked;

		let inputs = this.getInputs(axisy);

		for (const item of inputs) {
			item.checked = state;

			let axisxId: number = Number(
				item.id.replace('axisx_', '').replace('_' + axisy, ''),
			);

			this.onStateChange(axisxId, axisyId);
		}
	}

	onAxisXChange(axisxId: number) {
		let axisx: string = 'axisx_' + axisxId;

		let state: boolean = this.getInput(axisx).checked;

		let inputs = this.getInputs(axisx);

		for (const item of inputs) {
			item.checked = state;

			let axisyId: number = Number(
				item.id.replace(axisx, '').replace('_axisy_', ''),
			);

			this.onStateChange(axisxId, axisyId);
		}
	}

	onStateChange(axisxId: number, axisyId: number) {
		const axisx: string = `axisx_${axisxId}`;
		const axisy: string = `axisy_${axisyId}`;

		const axisxState: boolean = this.getAxisState(axisx);
		const axisyState: boolean = this.getAxisState(axisy);

		this.getInput(axisx).checked = !axisxState;
		this.getInput(axisy).checked = !axisyState;

		this.updateAxisState(!axisxState, !axisyState);
	}

	private updateAxisState(axisx: boolean, axisy: boolean) {
		let axis: HTMLInputElement = this.getInput('axises');

		if (!axisx || !axisy) {
			axis.checked = false;
			return;
		}

		axis.checked = this.getAxisState('axis');
	}

	private getAxisState(axisClass: string) {
		const checks: HTMLInputElement[] = this.getInputs(axisClass);

		return checks.some((x) => !x.checked);
	}

	private getInput(id: string) {
		return document.getElementById(id) as HTMLInputElement;
	}

	private getInputs(axisClass: string): HTMLInputElement[] {
		const inputs = document.getElementsByClassName(
			axisClass,
		) as HTMLCollectionOf<HTMLInputElement>;

		return Array.from(inputs);
	}
}
