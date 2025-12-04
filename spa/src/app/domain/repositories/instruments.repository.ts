import { Query } from '@core-common/data-grid/requests/query.request';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { ViInstrument } from '@core-modules/corporates/views/instrument.view';
import { CreateInstrumentRequest } from '@core-modules/corporates/requests/instrument-create.request';
import { ViInstrumentDetail } from '@core-modules/corporates/views/instrument-detail.view';
import { CreateGeneralInformationRequest } from '@core-modules/corporates/requests/general-information-reate.request';
import { ViGeneralInformationDetail } from '@core-modules/corporates/views/general-infomation-detail.view';

export abstract class InstrumentsRepository {
	abstract getAll(query: Query): Promise<ViGrid<ViInstrument> | undefined>;

	abstract getById(id: number): Promise<ViInstrumentDetail | undefined>;

	abstract create(request: CreateInstrumentRequest): Promise<number>;

	abstract delete(id: number): Promise<boolean>;

	abstract createGeneralInformation(
		instrumentId: number,
		request: CreateGeneralInformationRequest,
	): Promise<number>;

	abstract getGeneralInformationById(
		litigationId: number,
	): Promise<ViGeneralInformationDetail | undefined>;
}
