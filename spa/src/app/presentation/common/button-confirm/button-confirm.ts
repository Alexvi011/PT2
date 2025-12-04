import { Component, EventEmitter, Input, Output } from '@angular/core';
import { NgbTooltip } from '@ng-bootstrap/ng-bootstrap';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-button-confirm',
	imports: [NgbTooltip],
	templateUrl: './button-confirm.html',
})
export class ButtonConfirm {
	@Input() isDisabled: boolean = true;
	@Input() isCreation: boolean = true;

	// @Output() saving: EventEmitter<void> = new EventEmitter();
	@Output() canceling: EventEmitter<void> = new EventEmitter();

	readonly configuration = AppConfiguration;

	// onSave() {
	// 	this.saving.emit();
	// }

	onCancel() {
		this.canceling.emit();
	}
}
