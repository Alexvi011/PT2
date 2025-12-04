import { AfterContentInit, Component, inject } from '@angular/core';
import { NgbDropdownModule } from '@ng-bootstrap/ng-bootstrap';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Router } from '@angular/router';
import { MenuViewModel } from '@core-layout/menu/view-models/menu.view-model';

@Component({
	selector: 'app-menu',
	imports: [NgbDropdownModule],
	providers: [MenuViewModel],
	templateUrl: './menu.html',
	styleUrl: './menu.css',
})
export class Menu implements AfterContentInit {
	private readonly router = inject(Router);

	readonly viewModel = inject(MenuViewModel);

	readonly configuration = AppConfiguration;

	constructor() {}

	ngAfterContentInit(): void {
		void Promise.all([
			this.viewModel.onGetMenu(),
			this.viewModel.onGetPermissions(),
		]);
	}

	onNavigate(url: string) {
		this.router.navigate([url]);
	}
}
