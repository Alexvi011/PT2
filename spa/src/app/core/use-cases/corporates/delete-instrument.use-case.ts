import { inject, Injectable } from '@angular/core';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';

@Injectable({ providedIn: 'root' })
export class DeleteInstrumentUseCase {
	private readonly repository = inject(InstrumentsRepository);

	execute(id: number): Promise<boolean> {
		return this.repository.delete(id);
	}
}
