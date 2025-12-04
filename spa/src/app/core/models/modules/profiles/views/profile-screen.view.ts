import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { ViProfileAccess } from './profile-access.view';

export interface ViProfileScreen {
	id: ScreenKey;
	name: string;
	access: ViProfileAccess[];
}
