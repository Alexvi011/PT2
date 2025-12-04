import { Component, Input } from '@angular/core';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-time-out',
	imports: [],
	templateUrl: './time-out.html',
	styleUrl: './time-out.css',
})
export class TimeOut {
	@Input() countSeconds: number;

	readonly configuration = AppConfiguration;

	get formatTimeLeft(): string {
		const seconds: string = String(this.countSeconds).padStart(2, '0');

		return '00:' + seconds;
	}

	get circleDasharray(): string {
		const rawTimeFraction =
			this.countSeconds / this.configuration.settings.idle.info.threshold;

		const dif =
			rawTimeFraction -
			(1 / this.configuration.settings.idle.info.threshold) *
				(1 - rawTimeFraction);

		return `${(dif * 283).toFixed(0)} 283`;
	}

	get remainingPathColor(): string {
		if (
			this.countSeconds <=
			this.configuration.settings.idle.alert.threshold
		) {
			return this.configuration.settings.idle.alert.color;
		}

		if (
			this.countSeconds <=
			this.configuration.settings.idle.warning.threshold
		) {
			return this.configuration.settings.idle.warning.color;
		}

		return this.configuration.settings.idle.info.color;
	}

	constructor() {
		this.countSeconds = this.configuration.settings.idle.info.threshold;
	}
}
