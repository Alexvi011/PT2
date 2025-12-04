import { FunctionKey } from '../enums/function.key';
import { ScreenKey } from '../enums/screen.key';

export interface ViPermission {
	id: ScreenKey;
	name: string;
	functions: FunctionKey[];
}
