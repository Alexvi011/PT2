import { Directive, forwardRef } from '@angular/core';
import {
	NG_VALIDATORS,
	Validator,
	AbstractControl,
	ValidationErrors,
} from '@angular/forms';

@Directive({
	selector: '[text-validator]',
	providers: [
		{
			provide: NG_VALIDATORS,
			useExisting: forwardRef(() => TextValidatorDirective),
			multi: true,
		},
	],
})
export class TextValidatorDirective implements Validator {
	private readonly regex = new RegExp(
		/[^a-zA-ZáéíóúüñÁÉÍÓÚÜÑ0-9.,;:!?¿¡()[\]{}+\-/*\s]+/,
		'gm',
	);

	validate(control: AbstractControl): ValidationErrors | null {
		const value: string = <string>(control.value ?? '');

		if (value && this.regex.test(value)) {
			return { invalid_chars: { value: value } };
		}

		return null;
	}
}
