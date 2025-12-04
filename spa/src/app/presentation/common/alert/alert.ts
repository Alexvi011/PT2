import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { NavigationStart, Router } from '@angular/router';
import { AlertKey } from '@core-common/alert/alert.key';
import { AlertType } from '@core-common/alert/alert.type';
import { AlertViewModel } from '@core-common/alert/alert.view-model';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Subscription } from 'rxjs';

@Component({
	selector: 'app-alert',
	imports: [],
	templateUrl: './alert.html',
	styleUrl: './alert.css',
})
export class Alert implements OnInit, OnDestroy {
	private alertListening: Subscription | undefined;
	private navigateListening: Subscription | undefined;

	private readonly router = inject(Router);

	readonly configuration = AppConfiguration;

	alert: AlertViewModel;

	constructor() {
		this.alert = new AlertViewModel();
		console.log('AlertComponent renderizado');
	}

	ngOnInit(): void {
		this.alertListening = this.alert.onListening();

		this.navigateListening = this.router.events.subscribe((event) => {
			if (event instanceof NavigationStart) {
				this.alert.onClear();
			}
		});
	}

	ngOnDestroy(): void {
		if (this.alertListening) {
			this.alertListening.unsubscribe();
		}

		if (this.navigateListening) {
			this.navigateListening.unsubscribe();
		}
	}

	backgroundStyle(alert: AlertType) {
		if (!alert) {
			return;
		}

		switch (alert.type) {
			case AlertKey.info:
				return 'text-bg-info';
			case AlertKey.success:
				return 'text-bg-success';
			case AlertKey.warn:
				return 'text-bg-warning';
			case AlertKey.error:
				return 'text-bg-danger';
		}
	}

	iconStyle(alert: AlertType) {
		if (!alert) {
			return;
		}

		switch (alert.type) {
			case AlertKey.info:
				return 'bi bi-exclamation-circle-fill me-2';
			case AlertKey.success:
				return 'bi bi-check-circle-fill me-2';
			case AlertKey.warn:
				return 'bi bi-exclamation-diamond-fill me-2';
			case AlertKey.error:
				return 'bi bi-exclamation-triangle-fill me-2';
		}
	}

	progressStyle(alert: AlertType) {
		if (!alert) {
			return;
		}

		switch (alert.type) {
			case AlertKey.info:
				return 'alert-progress-info';
			case AlertKey.success:
				return 'alert-progress-success';
			case AlertKey.warn:
				return 'alert-progress-warning';
			case AlertKey.error:
				return 'alert-progress-danger';
		}
	}
}
