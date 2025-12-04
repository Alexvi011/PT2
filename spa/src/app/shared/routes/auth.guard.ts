import { inject, Injectable } from '@angular/core';
import { ActivatedRouteSnapshot, CanActivate, Router } from '@angular/router';
import { RouteResource } from '@shared/routes/route.resource';
import { StorageSetting } from '@shared/storage/storage.setting';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { ModuleKey } from '@core-layout/menu/enums/module.key';
import { RouteParamasType } from './route-params.type';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
	private readonly router = inject(Router);
	private readonly storage = inject(StorageSetting);
	private readonly access = inject(AccessProvider);

	async canActivate(route: ActivatedRouteSnapshot) {
		if (!this.storage.isUserLogged) {
			this.storage.isUserLogged = false;

			this.router.navigate([
				`${RouteResource.path.auth}/${RouteResource.path.login}`,
			]);

			return false;
		}

		const params: RouteParamasType = <RouteParamasType>route.data;

		if (
			params.module != ModuleKey.none &&
			!this.access.canNavigate(params.screen, params.function)
		) {
			this.router.navigate([RouteResource.path.home]);

			return false;
		}

		return true;
	}
}
