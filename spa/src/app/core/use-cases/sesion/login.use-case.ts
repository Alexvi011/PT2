import { inject, Injectable } from '@angular/core';
import { LoginRequest } from '@core-session/login.request';
import { ViSession } from '@core-session/session.view';
import { SessionRepository } from '@domain/repositories/session.repository';

@Injectable({ providedIn: 'root' })
export class LoginUseCase {
	private readonly sessionRepository = inject(SessionRepository);

	execute(request: LoginRequest): Promise<ViSession | undefined> {
		return this.sessionRepository.login(request);
	}
}
