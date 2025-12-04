import { inject, Injectable } from '@angular/core';
import { ProfileRequest } from '@core-modules/profiles/requests/profile.request';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';

@Injectable({ providedIn: 'root' })
export class CreateProfileUseCase {
	private readonly repository = inject(ProfilesRepository);

	execute(request: ProfileRequest): Promise<number> {
		return this.repository.create(request);
	}
}
