import { inject, Injectable } from '@angular/core';
import { UsersRepository } from '@domain/repositories/users.repository';

@Injectable({ providedIn: 'root' })
export class DeleteUserUseCase {
	private readonly repository = inject(UsersRepository);

	execute(id: number): Promise<boolean> {
		return this.repository.delete(id);
	}
}
