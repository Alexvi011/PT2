import { inject, Injectable } from '@angular/core';
import { ProfileRequest } from '@core-modules/profiles/requests/profile.request';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';

@Injectable({ providedIn: 'root' })
export class UpdateProfileUseCase {
	private readonly repository = inject(ProfilesRepository);

	execute(id: number, request: ProfileRequest): Promise<boolean> {
		return this.repository.update(id, request);
	}
}
