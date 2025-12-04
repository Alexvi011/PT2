import { inject, Injectable } from '@angular/core';
import { IdentificationRequest } from '@core-modules/litigations/requests/identification.request';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class CreateIdentificationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(
		litigationId: number,
		request: IdentificationRequest,
	): Promise<number> {
		return this.repository.createIdentification(litigationId, request);
	}
}
