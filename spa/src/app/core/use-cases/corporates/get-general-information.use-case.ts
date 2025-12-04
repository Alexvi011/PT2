import { inject, Injectable } from '@angular/core';
import { ViGeneralInformationDetail } from '@core-modules/corporates/views/general-infomation-detail.view';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';

@Injectable({ providedIn: 'root' })
export class GetGeneralInformationUseCase {
	private readonly repository = inject(InstrumentsRepository);

	execute(id: number): Promise<ViGeneralInformationDetail | undefined> {
		return this.repository.getGeneralInformationById(id);
	}
}
