import { ViShared } from '../../shared/views/shared.view';

export interface ViLitigation extends ViShared {
	alias: string;
	clasification: string;
	subject: string;
	status: string;
	updatedAt: Date;
}
