import { Provider } from '@angular/core';
import { AuthGuard } from './routes/auth.guard';

export const sharedProviders: Provider[] = [AuthGuard];
