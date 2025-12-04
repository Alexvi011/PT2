import { inject, Injectable } from '@angular/core';
import { ViPermission } from '@core-layout/menu/views/permission.view';
import { HomeRepository } from '@domain/repositories/home.repository';

@Injectable({ providedIn: 'root' })
export class GetPermissionsUseCase {
	private readonly repository = inject(HomeRepository);

	execute(): Promise<ViPermission[]> {
		return this.repository.getAcces();
	}
}
