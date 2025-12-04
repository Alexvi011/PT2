import { inject, Injectable } from '@angular/core';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';
import { ViRemedyDetail } from '@core-modules/litigations/views/remedy-detail.view';

@Injectable({ providedIn: 'root' })
export class GetRemediesUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(litigationId: number): Promise<ViRemedyDetail[]> {
		return this.repository.getRemedies(litigationId);
	}
}
