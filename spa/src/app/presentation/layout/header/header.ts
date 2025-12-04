import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { StorageSetting } from '@shared/storage/storage.setting';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { Subscription } from 'rxjs';
import { TimeoutController } from '@core-layout/time-out/time-out.controller';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { RouteResource } from '@shared/routes/route.resource';
import { Menu } from '@presentation-layout/menu/menu';

@Component({
	selector: 'app-header',
	imports: [NgbDropdownModule, FormsModule, Menu],
	templateUrl: './header.html',
	styleUrl: './header.css',
})
export class Header implements OnInit, OnDestroy {
	private startCountDown: Subscription | undefined;
	private restart: Subscription | undefined;
	private timeEnds: Subscription | undefined;
	private counting: Subscription | undefined;

	private readonly router = inject(Router);

	private readonly timer = inject(TimeoutController);
	readonly storage = inject(StorageSetting);

	readonly configuration = AppConfiguration;

	get srcImage(): string {
		return this.storage.sidebarIsCollapsed
			? 'assets/media/images/logo_asa.png'
			: 'assets/media/images/logotipo_asa.png';
	}

	isMenuCollapsed: boolean = true;

	constructor() {
		this.timer.init();
	}

	ngOnInit(): void {
		this.startCountDown = this.timer.onStartCountDown();

		this.counting = this.timer.onCounting();

		this.timeEnds = this.timer.onTimeEnds();

		this.restart = this.timer.onRestart();

		this.timer.startTimer();
	}

	ngOnDestroy(): void {
		if (this.startCountDown) {
			this.startCountDown.unsubscribe();
		}

		if (this.restart) {
			this.restart.unsubscribe();
		}

		if (this.timeEnds) {
			this.timeEnds.unsubscribe();
		}

		if (this.counting) {
			this.counting.unsubscribe();
		}

		this.timer.stopTimer();
	}

	onLogout() {
		this.timer.onLogout();
	}

	onNavigate(url: string = '') {
		if (!url) {
			url = RouteResource.path.home;
		}

		this.router.navigate([url]);
	}
}
