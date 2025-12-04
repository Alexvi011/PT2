import { ViShared } from '../../shared/views/shared.view';

export interface ViLitigationDetail extends ViShared {
	alias: string;
	clasificationId: number;
	clasification: string;
	subjectId: number;
	subject: string;
	administrationId: number;
	administration: string;
	statusId: number;
	status: string;
	updatedAt: Date;
}
