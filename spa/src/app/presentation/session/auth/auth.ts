import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-auth',
	imports: [RouterOutlet],
	templateUrl: './auth.html',
	styleUrl: './auth.css',
})
export class Auth {
	readonly configuration = AppConfiguration;
}
