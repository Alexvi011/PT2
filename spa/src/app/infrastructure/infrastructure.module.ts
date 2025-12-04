import { Provider } from '@angular/core';
import { SessionRepository } from '@domain/repositories/session.repository';
import { SessionService } from './services/session.service';
import { ProfilesRepository } from '@domain/repositories/profiles.repository';
import { ProfilesService } from './services/profiles.service';
import { UsersRepository } from '@domain/repositories/users.repository';
import { UsersService } from './services/users.service';
import { LitigationsRepository } from '@domain/repositories/litigations.repository';
import { LitigationsService } from './services/litigations.service';
import { InstrumentsRepository } from '@domain/repositories/instruments.repository';
import { InstrumentsService } from './services/instruments.service';
import { HomeService } from './services/home.service';
import { HomeRepository } from '@domain/repositories/home.repository';

export const infrastructureProviders: Provider[] = [
	{ provide: SessionRepository, useClass: SessionService },
	{ provide: HomeRepository, useClass: HomeService },
	{ provide: ProfilesRepository, useClass: ProfilesService },
	{ provide: UsersRepository, useClass: UsersService },
	{ provide: LitigationsRepository, useClass: LitigationsService },
	{ provide: InstrumentsRepository, useClass: InstrumentsService },
];
