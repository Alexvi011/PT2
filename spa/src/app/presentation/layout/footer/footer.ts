import { Component } from '@angular/core';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-footer',
	imports: [],
	templateUrl: './footer.html',
	styleUrl: './footer.css',
})
export class Footer {
	readonly configuration = AppConfiguration;

	constructor() {}
}
