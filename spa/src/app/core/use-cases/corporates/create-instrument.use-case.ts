import { inject, Injectable } from '@angular/core';
import { CreateInstrumentRequest } from '@core-modules/corporates/requests/instrument-create.request';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';

@Injectable({ providedIn: 'root' })
export class CreateInstrumentUseCase {
	private readonly repository = inject(InstrumentsRepository);

	execute(request: CreateInstrumentRequest): Promise<number> {
		return this.repository.create(request);
	}
}
