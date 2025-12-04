import { inject, Injectable } from '@angular/core';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';

@Injectable({ providedIn: 'root' })
export class GetLitigationUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(id: number): Promise<ViLitigationDetail | undefined> {
		return this.repository.getById(id);
	}
}
