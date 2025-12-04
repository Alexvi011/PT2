import { inject } from '@angular/core';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { AlertType } from './alert.type';

export class AlertViewModel {
	private readonly alertProvider = inject(AlertProvider);

	alerts: AlertType[] = [];

	onClear() {
		this.alertProvider.clear();
	}

	onListening() {
		return this.alertProvider.start().subscribe((alert) => {
			if (!alert.message) {
				this.alerts = this.alerts.filter((x) => x.keepRouting);

				for (const item of this.alerts) {
					delete item['keepRouting'];
				}

				return;
			}

			this.alerts.push(alert);

			setTimeout(() => {
				this.onRemove(alert);
			}, 4000);
		});
	}

	private onRemove(alert: AlertType) {
		if (!this.alerts.includes(alert)) {
			return;
		}

		this.alerts = this.alerts.filter((x) => x !== alert);
	}
}
