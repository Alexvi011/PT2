import { Query } from '@core-common/data-grid/requests/query.request';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { IdentificationRequest } from '@core-modules/litigations/requests/identification.request';
import { CreateLitigationRequest } from '@core-modules/litigations/requests/litigation-create.request';
import { RemedyRequest } from '@core-modules/litigations/requests/remedy.request';
import { ViAccountsReceivableLitigations } from '@core-modules/litigations/views/accounts-receivable-litigations.view';
import { ViHighRiskLitigations } from '@core-modules/litigations/views/high-risk-litigations.view';
import { ViIdentificationDetail } from '@core-modules/litigations/views/identification-detail.view';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { ViLitigation } from '@core-modules/litigations/views/litigation.view';
import { ViRemedyDetail } from '@core-modules/litigations/views/remedy-detail.view';
import { ViTotalLitigations } from '@core-modules/litigations/views/total-litigations.view';

export abstract class LitigationsRepository {
	abstract getAll(query: Query): Promise<ViGrid<ViLitigation> | undefined>;

	abstract getById(
		litigationId: number,
	): Promise<ViLitigationDetail | undefined>;

	abstract create(request: CreateLitigationRequest): Promise<number>;

	abstract delete(litigationId: number): Promise<boolean>;

	abstract close(litigationId: number): Promise<boolean>;

	abstract conclude(litigationId: number): Promise<boolean>;

	abstract getIdentificationById(
		litigationId: number,
	): Promise<ViIdentificationDetail | undefined>;

	abstract createIdentification(
		litigationId: number,
		request: IdentificationRequest,
	): Promise<number>;

	abstract updateIdentification(
		litigationId: number,
		identificationId: number,
		request: IdentificationRequest,
	): Promise<boolean>;

	abstract getRemedies(litigationId: number): Promise<ViRemedyDetail[]>;

	abstract createRemedy(
		litigationId: number,
		request: RemedyRequest,
	): Promise<number>;

	abstract getTotalLitigationsDashboard(): Promise<ViTotalLitigations[]>;

	abstract getHighRiskLitigationsDashboard(): Promise<
		ViHighRiskLitigations[]
	>;

	abstract getAccountsReceivableLitigationsDashboard(): Promise<
		ViAccountsReceivableLitigations[]
	>;
}
