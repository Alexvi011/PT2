import { inject, Injectable } from '@angular/core';
import { CreateGeneralInformationRequest } from '@core-modules/corporates/requests/general-information-reate.request';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';

@Injectable({ providedIn: 'root' })
export class CreateGeneralInformationUseCase {
	private readonly repository = inject(InstrumentsRepository);

	execute(
		instrumentId: number,
		request: CreateGeneralInformationRequest,
	): Promise<number> {
		return this.repository.createGeneralInformation(instrumentId, request);
	}
}
