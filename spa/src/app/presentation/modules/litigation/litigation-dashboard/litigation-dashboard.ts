import { CurrencyPipe, DatePipe, PercentPipe } from '@angular/common';
import { AfterContentInit, Component, inject } from '@angular/core';
import { LitigationDashboardViewModel } from '@core-modules/litigations/view-models/litigation-dashboard.view-model';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-litigation-dashboard',
	imports: [Skeleton, CurrencyPipe, DatePipe, PercentPipe],
	providers: [LitigationDashboardViewModel],
	templateUrl: './litigation-dashboard.html',
	styleUrl: './litigation-dashboard.css',
})
export class LitigationDashboard implements AfterContentInit {
	readonly viewModel = inject(LitigationDashboardViewModel);

	readonly configuration = AppConfiguration;

	private _datetime: Date;
	public get datetime(): Date {
		return this._datetime;
	}
	public set datetime(value: Date) {
		this._datetime = value;
	}

	constructor() {
		this._datetime = new Date();
	}

	ngAfterContentInit(): void {
		void this.onQuery();
	}

	async onQuery() {
		await this.viewModel.onGetDashboard();
	}
}
