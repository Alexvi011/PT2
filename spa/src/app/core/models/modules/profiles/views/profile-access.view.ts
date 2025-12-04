import { FunctionKey } from '@core-layout/menu/enums/function.key';

export interface ViProfileAccess {
	id: FunctionKey;
	name: string;
	isEnabled: boolean;
	isAllowed: boolean;
}
