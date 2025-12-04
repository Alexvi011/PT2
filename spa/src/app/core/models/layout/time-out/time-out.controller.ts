import { inject, Injectable } from '@angular/core';
import {
	NgbModal,
	NgbModalOptions,
	NgbModalRef,
} from '@ng-bootstrap/ng-bootstrap';
import {
	Idle,
	DocumentInterruptSource,
	StorageInterruptSource,
} from '@ng-idle/core';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { TimeOut } from '@presentation-layout/time-out/time-out';
import { StorageSetting } from '@shared/storage/storage.setting';
import { Router } from '@angular/router';
import { RouteResource } from '@shared/routes/route.resource';
import { SpinnerProvider } from '../../../../infrastructure/providers/spinner.provider';

@Injectable({ providedIn: 'root' })
export class TimeoutController {
	private timerModal: NgbModalRef | null = null;

	private readonly idle = inject(Idle);
	private readonly modal = inject(NgbModal);
	private readonly storage = inject(StorageSetting);
	private readonly spinner = inject(SpinnerProvider);
	private readonly router = inject(Router);

	private readonly configuration = AppConfiguration;

	constructor() {}

	init() {
		this.idle.setIdle(
			this.configuration.settings.lowerSessionTime -
				this.configuration.settings.idle.info.threshold,
		);

		this.idle.setTimeout(this.configuration.settings.idle.info.threshold);

		this.idle.setInterrupts([
			new DocumentInterruptSource(
				this.configuration.settings.idle.interruptions,
			),
			new StorageInterruptSource(),
		]);
	}

	onStartCountDown() {
		return this.idle.onIdleStart.subscribe(() => {
			this.timerModal = this.open();
		});
	}

	onCounting() {
		return this.idle.onTimeoutWarning.subscribe((countdown) => {
			if (!this.timerModal) {
				return;
			}

			this.timerModal.componentInstance.countSeconds = countdown % 60;
		});
	}

	onTimeEnds() {
		return this.idle.onTimeout.subscribe(() => {
			this.close();
			this.onLogout();
		});
	}

	onRestart() {
		return this.idle.onIdleEnd.subscribe(async () => {
			this.close();

			this.stopTimer();
			this.startTimer();
		});
	}

	private open() {
		const options: NgbModalOptions = {
			modalDialogClass: 'modal-dialog-timeout',
			size: 'sm',
			scrollable: false,
			keyboard: false,
			backdrop: 'static',
		};

		return this.modal.open(TimeOut, options);
	}

	private close() {
		if (this.timerModal) {
			this.timerModal.close();
		}
	}

	startTimer() {
		this.idle.watch();
	}

	stopTimer() {
		this.idle.stop();
	}

	onLogout() {
		this.modal.dismissAll();

		this.spinner.onIsVisible(false);

		this.storage.isUserLogged = false;

		this.router.navigate([
			`${RouteResource.path.auth}/${RouteResource.path.login}`,
		]);
	}
}
