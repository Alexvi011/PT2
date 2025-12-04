import { ViShared } from '@core-modules/shared/views/shared.view';

export interface ViRemedyDetail extends ViShared {
	appeal: string;
	judicialAuthority: string;
	number: string;
	proceduralStatus: string;
	resolution: Date;
}
