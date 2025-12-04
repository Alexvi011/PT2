import { Directive, forwardRef } from '@angular/core';
import {
	NG_VALIDATORS,
	Validator,
	AbstractControl,
	ValidationErrors,
} from '@angular/forms';

@Directive({
	selector: '[alphanumeric-validator]',
	providers: [
		{
			provide: NG_VALIDATORS,
			useExisting: forwardRef(() => AlphanumericValidatorDirective),
			multi: true,
		},
	],
})
export class AlphanumericValidatorDirective implements Validator {
	private readonly regex = new RegExp(/[^a-zA-Z0-9\s]+/, 'gm');

	validate(control: AbstractControl): ValidationErrors | null {
		const value = control.value;

		if (value && this.regex.test(value)) {
			return { invalid_chars: { value: value } };
		}

		return null;
	}
}
