import { inject, Injectable } from '@angular/core';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class DeleteLitigationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(id: number): Promise<boolean> {
		return this.repository.delete(id);
	}
}
