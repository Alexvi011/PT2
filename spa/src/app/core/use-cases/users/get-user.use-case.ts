import { inject, Injectable } from '@angular/core';
import { ViUserDetail } from '@core-modules/users/views/user-detail.view';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class GetUserByIdUseCase {
	private readonly repository = inject(UsersRepository);

	execute(id: number): Promise<ViUserDetail | undefined> {
		return this.repository.getById(id);
	}
}
