import { Component, inject, OnInit } from '@angular/core';
import { NavigationEnd, Route, Router, RouterOutlet } from '@angular/router';
import { Footer } from '@presentation-layout/footer/footer';
import { Header } from '@presentation-layout/header/header';
import { RouteResource } from '@shared/routes/route.resource';
import { StorageSetting } from '@shared/storage/storage.setting';
import { RouteParamasType } from '@shared/routes/route-params.type';
import { Alert } from '@presentation-common/alert/alert';
import { Spinner } from '@presentation-layout/spinner/spinner';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';

@Component({
	selector: 'app-root',
	imports: [RouterOutlet, Header, Footer, Alert, Spinner],
	templateUrl: './app.html',
	styleUrl: './app.css',
})
export class App implements OnInit {
	private readonly loginPath = `${RouteResource.path.auth}/${RouteResource.path.login}`;

	private readonly router = inject(Router);
	readonly spinner = inject(SpinnerProvider);
	readonly storage = inject(StorageSetting);

	constructor() {}

	ngOnInit(): void {
		void this.onRouting();
	}

	private async onRouting() {
		this.router.events.forEach((next) => {
			if (next instanceof NavigationEnd) {
				const path = this.decodePath(next.url);

				if (
					path === `${this.loginPath}` ||
					!this.storage.isUserLogged
				) {
					this.storage.isUserLogged = false;
					this.router.navigate([`${this.loginPath}`]);
					return;
				}

				const route: Route | undefined = this.router.config.find(
					(x) => x.path == path,
				);

				if (!route) {
					return;
				}

				const data: RouteParamasType = <RouteParamasType>route.data;

				this.storage.module = data.module;
				this.storage.screen = data.screen;
			}
		});
	}

	private decodePath(currentPath: string) {
		currentPath = currentPath.replace('/', '');

		const indexSlash: number = currentPath.indexOf('/');

		if (
			indexSlash == -1 ||
			currentPath === this.loginPath ||
			currentPath == RouteResource.path.home ||
			currentPath.includes(`/${RouteResource.params.create}`)
		) {
			return currentPath;
		}

		const id = currentPath.substring(indexSlash + 1, currentPath.length);

		return currentPath.replace(id, ':' + RouteResource.params.update);
	}
}
