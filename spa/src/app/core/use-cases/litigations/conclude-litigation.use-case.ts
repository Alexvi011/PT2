import { inject, Injectable } from '@angular/core';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class ConcludeLitigationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(id: number): Promise<boolean> {
		return this.repository.conclude(id);
	}
}
