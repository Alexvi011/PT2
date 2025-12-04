import { inject, Injectable } from '@angular/core';
import { CreateLitigationRequest } from '@core-modules/litigations/requests/litigation-create.request';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class CreateLitigationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(request: CreateLitigationRequest): Promise<number> {
		return this.repository.create(request);
	}
}
