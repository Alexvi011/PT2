import { Injectable } from '@angular/core';
import { NgbDatepickerI18n, NgbDateStruct } from '@ng-bootstrap/ng-bootstrap';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Injectable({ providedIn: 'root' })
export class DateBoxViewModel extends NgbDatepickerI18n {
	readonly configuration = AppConfiguration;

	constructor() {
		super();
	}

	override getWeekdayLabel(weekday: number): string {
		if (weekday == 7) weekday = 0;

		const day = this.configuration.language.calendar.days.find(
			(x) => x.id == weekday,
		);

		return day?.shortName ?? 'ddd';
	}

	override getWeekLabel(): string {
		return this.configuration.language.calendar.week;
	}

	override getMonthShortName(month: number): string {
		const monthName = this.configuration.language.calendar.months.find(
			(x) => x.id == month - 1,
		);

		return monthName?.shortName ?? 'MMM';
	}

	override getMonthFullName(month: number): string {
		const monthName = this.configuration.language.calendar.months.find(
			(x) => x.id == month - 1,
		);

		return monthName?.name ?? 'MMMM';
	}

	override getDayAriaLabel(date: NgbDateStruct): string {
		let dateElements: string[] =
			this.configuration.settings.datetime.dateFormat.split(
				this.configuration.settings.datetime.separator,
			);

		if (dateElements.length != 3) {
			dateElements = ['yyyy', 'MM', 'dd'];
		}

		for (let i = 0; i < dateElements.length; i++) {
			const element = dateElements[i] ?? '';

			if (element.includes('y')) {
				dateElements[i] = element
					.replace(element, date.year.toString())
					.padStart(element.length, '0');
				continue;
			}

			if (element.includes('M')) {
				dateElements[i] = element
					.replace(element, date.month.toString())
					.padStart(element.length, '0');
				continue;
			}

			if (element.includes('d')) {
				dateElements[i] = element
					.replace(element, date.day.toString())
					.padStart(element.length, '0');
			}
		}

		return dateElements.join(
			this.configuration.settings.datetime.separator,
		);
	}
}
