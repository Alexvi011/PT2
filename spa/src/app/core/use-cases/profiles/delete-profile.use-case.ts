import { inject, Injectable } from '@angular/core';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';

@Injectable({ providedIn: 'root' })
export class DeleteProfileUseCase {
	private readonly repository = inject(ProfilesRepository);

	execute(id: number): Promise<boolean> {
		return this.repository.delete(id);
	}
}
