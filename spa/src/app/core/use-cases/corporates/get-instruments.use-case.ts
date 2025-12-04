import { inject, Injectable } from '@angular/core';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { Query } from '@core-common/data-grid/requests/query.request';
import { ViInstrument } from '@core-modules/corporates/views/instrument.view';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';

@Injectable({ providedIn: 'root' })
export class GetInstrumentsUseCase {
	private readonly repository = inject(InstrumentsRepository);

	execute(request: Query): Promise<ViGrid<ViInstrument> | undefined> {
		return this.repository.getAll(request);
	}
}
