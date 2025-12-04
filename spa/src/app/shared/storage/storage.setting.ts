import { Injectable } from '@angular/core';
import { JwtHelperService } from '@auth0/angular-jwt';
import { ViPermission } from '@core-layout/menu/views/permission.view';
import { ViMenu } from '@core-layout/menu/views/menu.view';
import { ModuleKey } from '@core-layout/menu/enums/module.key';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { ViSession } from '@core-session/session.view';
import { StorageResource } from '@shared/storage/storage.resource';

@Injectable({ providedIn: 'root' })
export class StorageSetting {
	protected jwtService: JwtHelperService;

	get jwtToken(): string {
		return sessionStorage.getItem(StorageResource.authToken) ?? '';
	}
	set jwtToken(value: string) {
		sessionStorage.setItem(StorageResource.authToken, value ?? '');
	}

	get menu(): ViMenu[] {
		return (
			JSON.parse(sessionStorage.getItem(StorageResource.menu) ?? '[]') ??
			[]
		);
	}
	set menu(value: ViMenu[]) {
		sessionStorage.setItem(StorageResource.menu, JSON.stringify(value));
	}

	get access(): ViPermission[] {
		return (
			JSON.parse(
				sessionStorage.getItem(StorageResource.access) ?? '[]',
			) ?? []
		);
	}
	set access(value: ViPermission[]) {
		sessionStorage.setItem(StorageResource.access, JSON.stringify(value));
	}

	get module(): ModuleKey {
		return Number(sessionStorage.getItem(StorageResource.module) ?? 0);
	}
	set module(value: ModuleKey) {
		sessionStorage.setItem(StorageResource.module, value.toString());
	}

	get screen(): ScreenKey {
		return Number(sessionStorage.getItem(StorageResource.screen) ?? 0);
	}
	set screen(value: ScreenKey) {
		sessionStorage.setItem(StorageResource.screen, value.toString());
	}

	get themeVersion(): string {
		return (
			localStorage.getItem(StorageResource.theme) ??
			'clsCfg.settings.theme.default'
		);
	}
	set themeVersion(value: string) {
		localStorage.setItem(StorageResource.theme, value);
	}

	get sidebarIsCollapsed(): boolean {
		return (
			localStorage.getItem(StorageResource.sidebarIsCollapsed) === 'true'
		);
	}
	set sidebarIsCollapsed(value: boolean) {
		localStorage.setItem(
			StorageResource.sidebarIsCollapsed,
			JSON.stringify(value),
		);
	}

	get session(): ViSession {
		return (
			this.decodeJwtToken() ?? {
				UserId: 0,
				UserName: '',
				ProfileId: 0,
				ProfileName: '',
				Email: '',
			}
		);
	}

	get isUserLogged(): boolean {
		return this.session.UserId > 0 && this.session.ProfileId > 0;
	}
	set isUserLogged(value: boolean) {
		if (!value) {
			this.clear();
		}
	}

	constructor() {
		this.jwtService = new JwtHelperService();
	}

	private decodeJwtToken(): ViSession | undefined {
		if (!this.jwtToken) {
			return undefined;
		}

		if (this.jwtService.isTokenExpired(this.jwtToken)) {
			return undefined;
		}

		return this.jwtService.decodeToken(this.jwtToken) ?? undefined;
	}

	private clear(): void {
		sessionStorage.removeItem(StorageResource.authToken);
		sessionStorage.removeItem(StorageResource.menu);
		sessionStorage.removeItem(StorageResource.module);
		sessionStorage.removeItem(StorageResource.screen);

		sessionStorage.clear();
	}
}
