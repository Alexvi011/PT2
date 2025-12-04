import { inject, Injectable } from '@angular/core';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class DropdownUsersUseCase {
	private readonly repository = inject(UsersRepository);

	execute(): Promise<ViDropdown[]> {
		return this.repository.getDropdown();
	}
}
