import { inject, Injectable } from '@angular/core';
import { IdentificationRequest } from '@core-modules/litigations/requests/identification.request';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class UpdateIdentificationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(
		litigationId: number,
		identificationId: number,
		request: IdentificationRequest,
	): Promise<boolean> {
		return this.repository.updateIdentification(
			litigationId,
			identificationId,
			request,
		);
	}
}
