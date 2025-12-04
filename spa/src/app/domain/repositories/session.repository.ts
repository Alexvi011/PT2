import { LoginRequest } from '@core-session/login.request';
import { ViSession } from '@core-session/session.view';

export abstract class SessionRepository {
	abstract login(request: LoginRequest): Promise<ViSession | undefined>;
}
