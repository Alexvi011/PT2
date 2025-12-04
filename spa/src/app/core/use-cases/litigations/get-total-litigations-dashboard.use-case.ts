import { inject, Injectable } from '@angular/core';
import { ViTotalLitigations } from '@core-modules/litigations/views/total-litigations.view';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class GetTotalLitigationsDashboardUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(): Promise<ViTotalLitigations[]> {
		return this.repository.getTotalLitigationsDashboard();
	}
}
