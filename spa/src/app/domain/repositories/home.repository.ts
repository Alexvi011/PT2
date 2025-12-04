import { ViPermission } from '@core-layout/menu/views/permission.view';
import { ViMenu } from '@core-layout/menu/views/menu.view';

export abstract class HomeRepository {
	abstract getMenu(): Promise<ViMenu[]>;

	abstract getAcces(): Promise<ViPermission[]>;
}
