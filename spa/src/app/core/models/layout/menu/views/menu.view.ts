import { ViSubmenu } from './submenu.view';

export class ViMenu {
	constructor(
		public id: number,
		public name: string,
		public ico: string,
		public options: ViSubmenu[],
	) {}
}
