import { inject, Injectable } from '@angular/core';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { Query } from '@core-common/data-grid/requests/query.request';
import { ViUser } from '@core-modules/users/views/user.view';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class GetUsersUseCase {
	private readonly repository = inject(UsersRepository);

	execute(request: Query): Promise<ViGrid<ViUser> | undefined> {
		return this.repository.getAll(request);
	}
}
