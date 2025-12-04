import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { LoginUseCase } from '@core-use-cases/sesion/login.use-case';
import { ViSession } from '@core-session/session.view';
import { Router } from '@angular/router';
import { RouteResource } from '@shared/routes/route.resource';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-login',
	imports: [CommonModule, FormsModule],
	templateUrl: './login.html',
	styleUrl: './login.css',
})
export class Login {
	request: any = {};

	private readonly router = inject(Router);
	private readonly loginUseCase = inject(LoginUseCase);

	readonly configuration = AppConfiguration;

	constructor() {}

	async onSubmit() {
		const result: ViSession | undefined = await this.loginUseCase.execute(
			this.request,
		);

		if (result) {
			this.router.navigate([RouteResource.path.home]);
		}
	}
}
