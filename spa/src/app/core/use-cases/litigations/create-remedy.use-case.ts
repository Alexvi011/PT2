import { inject, Injectable } from '@angular/core';
import { RemedyRequest } from '@core-modules/litigations/requests/remedy.request';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class CreateRemedyUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(litigationId: number, request: RemedyRequest): Promise<number> {
		return this.repository.createRemedy(litigationId, request);
	}
}
