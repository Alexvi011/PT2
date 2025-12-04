import {
	AfterContentInit,
	Component,
	EventEmitter,
	Input,
	OnChanges,
	Output,
	SimpleChanges,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TimeType } from '@core-layout/time.type';
import { NgbTimepicker, NgbTimeStruct } from '@ng-bootstrap/ng-bootstrap';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-time-box',
	imports: [NgbTimepicker, FormsModule],
	templateUrl: './time-box.html',
	styleUrl: './time-box.css',
})
export class TimeBox implements AfterContentInit, OnChanges {
	@Input() disabled: boolean = false;
	@Input() byPeriod: boolean = false;
	@Input() showSeconds: boolean = false;
	@Input() valMinTime: boolean = false;

	@Input() startTime: TimeType | undefined;
	@Output() startTimeChange = new EventEmitter<TimeType>();
	@Input() endTime: TimeType | undefined;
	@Output() endTimeChange = new EventEmitter<TimeType>();

	readonly configuration = AppConfiguration;

	register: any = {};

	constructor() {}

	ngAfterContentInit(): void {
		if (this.startTime) {
			this.register.startTime = this.startTime;
		} else {
			this.register.startTime = { hour: 6, minute: 0, second: 0 };
		}

		if (this.endTime) {
			this.register.endTime = this.endTime;
		} else {
			this.register.endTime = { hour: 18, minute: 0, second: 0 };
		}

		this.onTimeChange();
	}

	ngOnChanges(changes: SimpleChanges) {
		if (changes['startTime'] && this.startTime) {
			this.register.startTime = this.startTime;
		}

		if (changes['endTime'] && this.endTime) {
			this.register.endTime = this.endTime;
		}
	}

	onTimeChange() {
		if (!this.register.startTime || !this.register.endTime) {
			return;
		}

		if (this.valMinTime) {
			const time = new Date();

			const minimumTime: TimeType = {
				hour: time.getHours(),
				minute: time.getMinutes(),
				second: 0,
			};

			const minTime = this.onConvertTypeToNumber(minimumTime);
			const fromTime = this.onConvertTypeToNumber(
				this.register.startTime,
			);

			if (fromTime < minTime) {
				this.register.startTime = minimumTime;
			}
		}

		if (!this.byPeriod) {
			this.onStartTimeChange(this.register.startTime);
			return;
		}

		const fromTime = this.onConvertTypeToNumber(this.register.startTime);
		const toTime = this.onConvertTypeToNumber(this.register.endTime);

		if (fromTime > toTime) {
			this.register.endTime = this.register.startTime;
		}

		this.onStartTimeChange(this.register.startTime);
		this.onEndTimeChange(this.register.endTime);
	}

	private onStartTimeChange(value: NgbTimeStruct) {
		this.startTime = value;
		this.startTimeChange.emit(this.startTime);
	}

	private onEndTimeChange(value: NgbTimeStruct) {
		this.endTime = value;
		this.endTimeChange.emit(this.endTime);
	}

	private onConvertTypeToNumber(time: any) {
		if (!time) {
			return 0;
		}

		let minute: number = time.minute / 60;
		let second: number = time.second / 6000;

		return time.hour + minute + second;
	}
}
