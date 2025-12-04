import { inject, Injectable } from '@angular/core';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { Query } from '@core-common/data-grid/requests/query.request';
import { ViLitigation } from '@core-modules/litigations/views/litigation.view';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';

@Injectable({ providedIn: 'root' })
export class GetLitigationsUseCase {
	private readonly repository = inject(LitigationsRepository);

	execute(request: Query): Promise<ViGrid<ViLitigation> | undefined> {
		return this.repository.getAll(request);
	}
}
