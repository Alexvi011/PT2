import { inject, Injectable } from '@angular/core';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';
import { ViInstrumentDetail } from '@core-modules/corporates/views/instrument-detail.view';

@Injectable({ providedIn: 'root' })
export class GetInstrumentUseCase {
	private readonly repository = inject(InstrumentsRepository);

	execute(id: number): Promise<ViInstrumentDetail | undefined> {
		return this.repository.getById(id);
	}
}
