import { FunctionKey } from '@core-layout/menu/enums/function.key';
import { ModuleKey } from '@core-layout/menu/enums/module.key';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';

export type RouteParamasType = {
	module: ModuleKey;
	screen: ScreenKey;
	function: FunctionKey;
};
