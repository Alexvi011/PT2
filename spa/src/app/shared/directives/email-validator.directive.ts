import { Directive, forwardRef } from '@angular/core';
import {
	NG_VALIDATORS,
	Validator,
	AbstractControl,
	ValidationErrors,
} from '@angular/forms';

@Directive({
	selector: '[email-validator]',
	providers: [
		{
			provide: NG_VALIDATORS,
			useExisting: forwardRef(() => EmailValidatorDirective),
			multi: true,
		},
	],
})
export class EmailValidatorDirective implements Validator {
	private readonly regex = new RegExp(/[^a-zA-Z0-9._-]+/, 'gm');

	validate(control: AbstractControl): ValidationErrors | null {
		const value = control.value;

		if (value && this.regex.test(value)) {
			return { invalid_chars: { value: value } };
		}

		return null;
	}
}
