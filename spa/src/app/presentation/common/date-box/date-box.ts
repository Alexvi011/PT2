import { DateBoxViewModel } from '@core-common/date-box/date-box.view-model';
import { AppConfiguration } from '@shared/settings/app.configuration';
import {
	AfterContentInit,
	Component,
	EventEmitter,
	inject,
	Input,
	Output,
} from '@angular/core';
import {
	NgbCalendar,
	NgbDate,
	NgbDateParserFormatter,
	NgbDatepickerI18n,
	NgbDatepickerModule,
} from '@ng-bootstrap/ng-bootstrap';

@Component({
	selector: 'app-date-box',
	imports: [NgbDatepickerModule],
	providers: [{ provide: NgbDatepickerI18n, useClass: DateBoxViewModel }],
	templateUrl: './date-box.html',
	styleUrl: './date-box.css',
})
export class DateBox implements AfterContentInit {
	@Input() id: string;
	@Input() required: boolean;
	@Input() disabled: boolean;

	@Input() minDate: Date | undefined;
	@Input() maxDate: Date | undefined;
	@Input() byPeriod: boolean;

	@Input() startDate: Date | undefined;
	@Output() startDateChange = new EventEmitter<Date | undefined>();

	@Input() endDate: Date | undefined;
	@Output() endDateChange = new EventEmitter<Date | undefined>();

	private startDateBackup: Date | undefined;
	private endDateBackup: Date | undefined;

	today: NgbDate;
	fromDate: NgbDate | null = null;
	toDate: NgbDate | null = null;
	hoveredDate: NgbDate | null = null;

	minimumDate: any;
	maximumDate: any;

	readonly formatter = inject(NgbDateParserFormatter);
	readonly calendar = inject(NgbCalendar);

	readonly configuration = AppConfiguration;

	get outsideDays(): string {
		return this.configuration.settings.datetime.showOutsideDays
			? 'visible'
			: 'collapsed';
	}

	get showWeekNumbers(): boolean {
		return this.configuration.settings.datetime.showWeekNumbers;
	}

	get disabledWeekendDays(): (date: NgbDate) => boolean {
		if (this.configuration.settings.datetime.disabledWeekendDays)
			return (date: NgbDate) => this.calendar.getWeekday(date) >= 6;

		return () => false;
	}

	get startDateValid(): boolean {
		if (!this.required) return true;

		return !!this.startDate;
	}

	get endDateValid(): boolean {
		if (!this.required) return true;

		return !!this.endDate;
	}

	constructor() {
		this.id = this.configuration.language.app.id;

		this.required = false;
		this.disabled = false;

		this.byPeriod = false;

		this.minimumDate = {
			year: this.configuration.settings.datetime.minYear,
			month: 1,
			day: 1,
		};
		this.maximumDate = {
			year: this.configuration.settings.datetime.maxYear,
			month: 12,
			day: 31,
		};

		this.today = this.calendar.getToday();
	}

	ngAfterContentInit(): void {
		this.minimumDate = this.limitMinDate();
		this.maximumDate = this.limitMaxDate();

		this.startDateBackup = this.startDate;
		this.endDateBackup = this.endDate;

		this.fromDateToNgbDate(this.startDate, true);
		this.fromDateToNgbDate(this.endDate, false);
	}

	private limitMinDate() {
		if (!this.minDate)
			return {
				year: this.configuration.settings.datetime.minYear,
				month: 1,
				day: 1,
			};

		return {
			year: this.minDate.getFullYear(),
			month: this.minDate.getMonth() + 1,
			day: this.minDate.getDate(),
		};
	}

	private limitMaxDate() {
		if (!this.maxDate)
			return {
				year: this.configuration.settings.datetime.maxYear,
				month: 12,
				day: 31,
			};

		return {
			year: this.maxDate.getFullYear(),
			month: this.maxDate.getMonth() + 1,
			day: this.maxDate.getDate(),
		};
	}

	onDateSelection(date: NgbDate | null) {
		if (!this.byPeriod) {
			this.fromDate = date;
			this.onStartDateChange(this.fromDate);
			return;
		}

		if (date == null) {
			this.fromDateToNgbDate(this.startDateBackup, true);
			this.fromDateToNgbDate(this.endDateBackup, false);
		} else if (date?.after(this.fromDate) && date?.before(this.toDate)) {
			this.fromDate = date;
			this.onStartDateChange(this.fromDate);
		} else if (this.fromDate && this.toDate && date?.after(this.fromDate)) {
			this.toDate = date;
			this.onEndDateChange(this.toDate);
		} else {
			this.toDate = date;
			this.fromDate = date;

			this.onStartDateChange(this.fromDate);
			this.onEndDateChange(this.toDate);
		}
	}

	isHovered(date: NgbDate) {
		return (
			this.fromDate &&
			!this.toDate &&
			this.hoveredDate &&
			date.after(this.fromDate) &&
			date.before(this.hoveredDate)
		);
	}

	isInside(date: NgbDate) {
		return (
			this.toDate && date.after(this.fromDate) && date.before(this.toDate)
		);
	}

	isRange(date: NgbDate) {
		return (
			date.equals(this.fromDate) ||
			(this.toDate && date.equals(this.toDate)) ||
			this.isInside(date) ||
			this.isHovered(date)
		);
	}

	validateInput(currentValue: NgbDate | null, input: string): NgbDate | null {
		const parsed = this.formatter.parse(input);
		return parsed && this.calendar.isValid(NgbDate.from(parsed))
			? NgbDate.from(parsed)
			: currentValue;
	}

	private onStartDateChange(value: NgbDate | null) {
		this.startDate = this.fromNgbDateToDate(value);
		this.startDateChange.emit(this.startDate);
	}

	private onEndDateChange(value: NgbDate | null) {
		this.endDate = this.fromNgbDateToDate(value);
		this.endDateChange.emit(this.endDate);
	}

	private fromNgbDateToDate(value: NgbDate | null): Date | undefined {
		if (value == null) return undefined;

		return new Date(value.year, value.month - 1, value.day);
	}

	private fromDateToNgbDate(date: any, start: boolean) {
		if (start) {
			this.fromDate = this.calendar.getToday();

			if (!date) {
				this.onStartDateChange(this.fromDate);
				return;
			}

			this.setDateValues(date, this.fromDate);
			this.onStartDateChange(this.fromDate);
		}

		if (!start) {
			this.toDate = this.calendar.getNext(
				this.calendar.getToday(),
				'd',
				30,
			);

			if (!date) {
				this.onEndDateChange(this.toDate);
				return;
			}

			this.setDateValues(date, this.toDate);
			this.onEndDateChange(this.toDate);
		}
	}

	private setDateValues(date: any, ngbDate: NgbDate) {
		if (!(date instanceof Date)) date = new Date(date);

		ngbDate.year = date.getFullYear();
		ngbDate.month = date.getMonth() + 1;
		ngbDate.day = date.getDate();
	}
}
