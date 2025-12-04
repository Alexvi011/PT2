import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { Router } from '@angular/router';
import { BreadcrumbType } from '@core-layout/breadcrumb/breadcrumb.type';
import { ViMenu } from '@core-layout/menu/views/menu.view';
import { ViSubmenu } from '@core-layout/menu/views/submenu.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { StorageSetting } from '@shared/storage/storage.setting';

@Component({
	selector: 'app-breadcrumb',
	imports: [],
	templateUrl: './breadcrumb.html',
	styleUrl: './breadcrumb.css',
})
export class Breadcrumb implements AfterContentInit {
	@Input() isCreation: boolean = true;
	@Input() route: string = '';
	@Input() specialName: string = '';

	breadcrumb: BreadcrumbType | undefined;

	private readonly router = inject(Router);
	readonly storage = inject(StorageSetting);

	private readonly configuration = AppConfiguration;

	get applySubtitle(): boolean {
		return this.route != '';
	}

	get subtitle(): string {
		if (this.specialName) {
			return this.specialName;
		}

		return this.isCreation
			? this.configuration.language.title.create
			: this.configuration.language.title.update;
	}

	constructor() {}

	ngAfterContentInit(): void {
		const module = this.getModule();

		if (!module) {
			this.getTitles('module_name', 'screen_name', '');
			return;
		}

		const screen = this.getScreen(module);

		if (!screen) {
			this.getTitles(module.name, 'screen_name', '');
			return;
		}

		this.getTitles(module.name, screen.name, screen.ico);
	}

	getTitles = (module: string, screen: string, ico: string): void => {
		this.breadcrumb = {
			module,
			screen,
			ico,
		};
	};

	getModule = (): ViMenu | undefined =>
		this.storage.menu.find((x) => x.id == this.storage.module);

	getScreen = (module: ViMenu): ViSubmenu | undefined =>
		module.options.find((x) => x.id == this.storage.screen);

	onNavigate = () => this.router.navigate([`/${this.route}`]);
}
