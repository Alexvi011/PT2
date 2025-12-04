import { ProfileAccessRequest } from './profile-access.request';

export interface ProfileRequest {
	name: string;
	description: string;
	access: ProfileAccessRequest[];
}
