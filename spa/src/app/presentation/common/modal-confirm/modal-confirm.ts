import { Component, EventEmitter, Input, Output } from '@angular/core';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-modal-confirm',
	imports: [],
	templateUrl: './modal-confirm.html',
})
export class ModalConfirm {
	@Input() type:
		| 'create'
		| 'update'
		| 'delete'
		| 'deleteDetail'
		| 'toggle-status'
		| 'close-litigation'
		| 'conclude-litigation'
		| '' = '';

	@Output() scape: EventEmitter<void> = new EventEmitter();
	@Output() confirm: EventEmitter<void> = new EventEmitter();

	readonly configuration = AppConfiguration;

	get questionHeader(): string {
		switch (this.type) {
			case 'create':
				return this.configuration.language.modal.title.create;
			case 'update':
				return this.configuration.language.modal.title.update;
			case 'delete':
				return this.configuration.language.modal.title.delete;
			case 'toggle-status':
				return this.configuration.language.modal.title.toggle;
			case 'close-litigation':
				return this.configuration.language.modal.title.closeLitigation;
			case 'conclude-litigation':
				return this.configuration.language.modal.title
					.concludeLitigation;
			default:
				return '';
		}
	}

	get questionBody(): string {
		switch (this.type) {
			case 'create':
				return this.configuration.language.modal.question.create;
			case 'update':
				return this.configuration.language.modal.question.update;
			case 'delete':
				return this.configuration.language.modal.question.delete;
			case 'toggle-status':
				return this.configuration.language.modal.question.toggle;
			case 'close-litigation':
				return this.configuration.language.modal.question
					.closeLitigation;
			case 'conclude-litigation':
				return this.configuration.language.modal.question
					.concludeLitigation;
			default:
				return this.configuration.language.modal.question.action;
		}
	}

	constructor() {}

	eventConfirm() {
		this.confirm.emit();
	}

	eventClose() {
		this.scape.emit();
	}
}
