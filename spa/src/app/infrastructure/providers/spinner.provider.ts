import { Injectable, signal, WritableSignal } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class SpinnerProvider {
	visually: WritableSignal<boolean> = signal(false);

	onIsVisible(visible: boolean): void {
		this.visually.set(visible);
	}
}
