import { Directive, forwardRef } from '@angular/core';
import {
	NG_VALIDATORS,
	Validator,
	AbstractControl,
	ValidationErrors,
} from '@angular/forms';

@Directive({
	selector: '[alphabetical-validator]',
	providers: [
		{
			provide: NG_VALIDATORS,
			useExisting: forwardRef(() => AlphabeticalValidatorDirective),
			multi: true,
		},
	],
})
export class AlphabeticalValidatorDirective implements Validator {
	private readonly regex = new RegExp(/[^a-zA-Z\s]+/, 'gm');

	validate(control: AbstractControl): ValidationErrors | null {
		const value = control.value;

		if (value && this.regex.test(value)) {
			return { invalid_chars: { value: value } };
		}

		return null;
	}
}
