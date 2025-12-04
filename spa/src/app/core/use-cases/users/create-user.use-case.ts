import { inject, Injectable } from '@angular/core';
import { CreateUserRequest } from '@core-modules/users/requests/user-create.request';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class CreateUserUseCase {
	private readonly repository = inject(UsersRepository);

	execute(request: CreateUserRequest): Promise<number> {
		return this.repository.create(request);
	}
}
