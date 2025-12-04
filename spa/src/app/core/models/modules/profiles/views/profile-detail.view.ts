import { ViProfileModule } from './profile-module.view';

export interface ViProfileDetail {
	name: string;
	description: string;
	modules: ViProfileModule[];
}
