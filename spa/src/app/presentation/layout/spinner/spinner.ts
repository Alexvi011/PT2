import { Component } from '@angular/core';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-spinner',
	imports: [],
	templateUrl: './spinner.html',
	styleUrl: './spinner.css',
})
export class Spinner {
	readonly configuration = AppConfiguration;
}
