import { inject, Injectable } from '@angular/core';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { Query } from '@core-common/data-grid/requests/query.request';
import { ViProfile } from '@core-modules/profiles/views/profile.view';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';

@Injectable({ providedIn: 'root' })
export class GetProfilesUseCase {
	private readonly repository = inject(ProfilesRepository);

	execute(request: Query): Promise<ViGrid<ViProfile> | undefined> {
		return this.repository.getAll(request);
	}
}
