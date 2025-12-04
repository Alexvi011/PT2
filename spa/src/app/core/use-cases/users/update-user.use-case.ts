import { inject, Injectable } from '@angular/core';
import { UpdateUserRequest } from '@core-modules/users/requests/user-update.request';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class UpdateUserUseCase {
	private readonly repository = inject(UsersRepository);

	execute(id: number, request: UpdateUserRequest): Promise<boolean> {
		return this.repository.update(id, request);
	}
}
