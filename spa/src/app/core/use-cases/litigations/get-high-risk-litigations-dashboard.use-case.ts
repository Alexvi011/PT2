import { inject, Injectable } from '@angular/core';
import { ViHighRiskLitigations } from '@core-modules/litigations/views/high-risk-litigations.view';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class GetHighRiskLitigationsDashboardUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(): Promise<ViHighRiskLitigations[]> {
		return this.repository.getHighRiskLitigationsDashboard();
	}
}
