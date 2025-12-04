import { inject, Injectable } from '@angular/core';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';
import { ViIdentificationDetail } from '@core-modules/litigations/views/identification-detail.view';

@Injectable({ providedIn: 'root' })
export class GetIdentificationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(litigationId: number): Promise<ViIdentificationDetail | undefined> {
		return this.repository.getIdentificationById(litigationId);
	}
}
