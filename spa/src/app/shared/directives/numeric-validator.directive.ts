import { Directive, forwardRef } from '@angular/core';
import {
	NG_VALIDATORS,
	Validator,
	AbstractControl,
	ValidationErrors,
} from '@angular/forms';

@Directive({
	selector: '[numeric-validator]',
	providers: [
		{
			provide: NG_VALIDATORS,
			useExisting: forwardRef(() => NumericValidatorDirective),
			multi: true,
		},
	],
})
export class NumericValidatorDirective implements Validator {
	private readonly regex = new RegExp(/[^D]+/, 'gm');

	validate(control: AbstractControl): ValidationErrors | null {
		const value = control.value;

		if (value && this.regex.test(value)) {
			return { invalid_chars: { value: value } };
		}

		return null;
	}
}
