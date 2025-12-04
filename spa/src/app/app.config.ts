import {
	ApplicationConfig,
	provideBrowserGlobalErrorListeners,
	provideZoneChangeDetection,
} from '@angular/core';
import { provideRouter } from '@angular/router';
import { routes } from './shared/routes/app.routes';
import { infrastructureProviders } from '@infrastructure/infrastructure.module';
import { sharedProviders } from '@shared/shared.module';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpInterceptorProvider } from '@infrastructure/providers/http-interceptor.provider';
import { provideNgxSkeletonLoader } from 'ngx-skeleton-loader';
import { provideNgIdle } from '@ng-idle/core';

export const appConfig: ApplicationConfig = {
	providers: [
		provideBrowserGlobalErrorListeners(),
		provideZoneChangeDetection({ eventCoalescing: true }),
		provideRouter(routes),
		provideHttpClient(withInterceptors([HttpInterceptorProvider])),
		provideNgIdle(),
		provideNgxSkeletonLoader({
			animation: 'progress-dark',
			loadingText: 'This item is actually loading...',
			theme: {
				extendsFromRoot: true,
				display: 'block',
				position: 'relative',
			},
		}),
		...infrastructureProviders,
		...sharedProviders,
	],
};
