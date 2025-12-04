import { inject, Injectable } from '@angular/core';
import { ViUserDetail } from '@core-modules/users/views/user-detail.view';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class ValidateUserUseCase {
	private readonly repository = inject(UsersRepository);

	execute(employee: number): Promise<ViUserDetail | undefined> {
		return this.repository.validate(employee);
	}
}
