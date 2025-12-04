import { ViShared } from '../../shared/views/shared.view';

export interface ViUser extends ViShared {
	employee: number;
	dependency: string;
	fullname: string;
	username: string;
	profile: string;
}
