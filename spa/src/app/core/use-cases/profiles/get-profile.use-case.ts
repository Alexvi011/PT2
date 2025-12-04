import { inject, Injectable } from '@angular/core';
import { ViProfileDetail } from '@core-modules/profiles/views/profile-detail.view';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';

@Injectable({ providedIn: 'root' })
export class GetProfileByIdUseCase {
	private readonly repository = inject(ProfilesRepository);

	execute(id: number): Promise<ViProfileDetail | undefined> {
		return this.repository.getById(id);
	}
}
