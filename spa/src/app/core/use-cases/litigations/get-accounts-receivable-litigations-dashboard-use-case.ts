import { inject, Injectable } from '@angular/core';
import { ViAccountsReceivableLitigations } from '@core-modules/litigations/views/accounts-receivable-litigations.view';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class GetAccountsReceivableLitigationsDashboardUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(): Promise<ViAccountsReceivableLitigations[]> {
		return this.repository.getAccountsReceivableLitigationsDashboard();
	}
}
