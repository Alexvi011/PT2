import { Observable, Subject } from 'rxjs';
import { Injectable } from '@angular/core';
import { AlertKey } from '@core-common/alert/alert.key';
import { AlertType } from '@core-common/alert/alert.type';

@Injectable({ providedIn: 'root' })
export class AlertProvider {
	private readonly subject = new Subject<AlertType>();

	constructor() {}

	private new(alert: AlertType) {
		this.subject.next(alert);
	}

	start(): Observable<AlertType> {
		return this.subject.asObservable();
	}

	success(message: string, keepRouting: boolean = true) {
		this.new({ type: AlertKey.success, message, keepRouting });
	}

	warn(message: string, keepRouting: boolean = true) {
		this.new({ type: AlertKey.warn, message, keepRouting });
	}

	error(message: string, keepRouting: boolean = true) {
		this.new({ type: AlertKey.error, message, keepRouting });
	}

	info(message: string, keepRouting: boolean = true) {
		this.new({ type: AlertKey.info, message, keepRouting });
	}

	clear() {
		this.subject.next({ message: '', type: AlertKey.info });
	}
}
