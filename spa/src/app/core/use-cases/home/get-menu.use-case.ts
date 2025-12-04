import { inject, Injectable } from '@angular/core';
import { ViMenu } from '@core-layout/menu/views/menu.view';
import { HomeRepository } from '@domain/repositories/home.repository';

@Injectable({ providedIn: 'root' })
export class GetMenuUseCase {
	private readonly repository = inject(HomeRepository);

	execute(): Promise<ViMenu[]> {
		return this.repository.getMenu();
	}
}
