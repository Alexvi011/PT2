import { inject, Injectable } from '@angular/core';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';

@Injectable({ providedIn: 'root' })
export class DropdownProfilesUseCase {
	private readonly repository = inject(ProfilesRepository);

	execute(): Promise<ViDropdown[]> {
		return this.repository.getDropdown();
	}
}
