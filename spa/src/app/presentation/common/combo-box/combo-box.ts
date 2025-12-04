import { FormsModule } from '@angular/forms';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { NgbTooltipModule } from '@ng-bootstrap/ng-bootstrap';
import { AppConfiguration } from '@shared/settings/app.configuration';
import {
	AfterContentInit,
	Component,
	EventEmitter,
	Input,
	OnChanges,
	OnDestroy,
	Output,
	SimpleChanges,
} from '@angular/core';
import {
	Subscription,
	fromEvent,
	map,
	debounceTime,
	distinctUntilChanged,
} from 'rxjs';

@Component({
	selector: 'app-combo-box',
	imports: [FormsModule, NgbTooltipModule],
	templateUrl: './combo-box.html',
	styleUrl: './combo-box.css',
})
export class ComboBox implements OnDestroy, AfterContentInit, OnChanges {
	@Input() id: string;
	@Input() disabled: boolean = false;
	@Input() multiselect: boolean = false;

	@Input() required: boolean = false;
	@Input() errorMessage: string;

	@Input() showOptionAll: boolean = false;
	@Input() allowSearch: boolean = false;

	@Input() options: ViDropdown[] = [];

	@Input() index: any;
	@Output() indexChange = new EventEmitter<any>();

	private subscription: Subscription | undefined;
	private textSearched: string;
	private selectedOption: ViDropdown;
	private selectedOptions: ViDropdown[];

	readonly configuration = AppConfiguration;

	showOptions: boolean;
	inside: boolean;
	combo: any = { textSelection: '' };

	private get comboTextSelection(): string {
		if (this.index == undefined || this.index == -1) {
			this.selectedOption = this.defaultOption();
			this.selectedOptions = [];
			return '';
		}

		if (this.multiselect) {
			if (!Array.isArray(this.index) || this.index.length === 0) {
				this.selectedOptions = [];
				return '';
			}

			let options: number = (<number[]>this.index).length;

			return `${this.configuration.language.title.selectedOptions}${options}`;
		}

		if (this.index == 0 && !Array.isArray(this.index)) {
			return this.showOptionAll
				? this.configuration.language.title.allOption
				: '';
		}

		this.selectedOption =
			this.filteredOptions.find((x) => x.key == <number>this.index) ||
			this.defaultOption();

		return this.selectedOption.value || '';
	}

	get filteredOptions(): ViDropdown[] {
		if (!this.textSearched) {
			return this.options;
		}

		return this.options.filter((x) =>
			x.value.toLowerCase().includes(this.textSearched.toLowerCase()),
		);
	}

	get anyOptions(): boolean {
		return this.filteredOptions.length > 0;
	}

	get optAllChecked(): boolean {
		if (this.options.length <= 0) {
			return false;
		}

		return this.selectedOptions.length == this.options.length;
	}

	constructor() {
		this.id = this.configuration.language.app.id;
		this.errorMessage =
			this.configuration.language.feedback.required.default;
		this.textSearched = '';
		this.showOptions = false;
		this.inside = false;
		this.selectedOption = this.defaultOption();
		this.selectedOptions = [];

		this.index = this.multiselect ? [] : -1;
	}

	ngOnDestroy(): void {
		if (this.subscription) this.subscription.unsubscribe();
	}

	ngAfterContentInit(): void {
		setTimeout(() => {
			if (this.allowSearch) {
				const comboSearch: HTMLInputElement = document.getElementById(
					this.id + 'ComboSearch',
				) as HTMLInputElement;

				if (!comboSearch) return;

				this.subscription = fromEvent(comboSearch, 'keyup')
					.pipe(
						map((event: any) => event.target.value),
						debounceTime(
							this.configuration.settings.preventSearchFor,
						),
						distinctUntilChanged(),
					)
					.subscribe((text: string) => {
						this.textSearched = text;
					});
			}

			if (this.index == undefined) return;

			if (this.index == -1) return;

			if (this.multiselect) {
				this.selectedOptions = [];

				for (const option of this.filteredOptions) {
					if ((<number[]>this.index).some((x) => x == option.key)) {
						this.selectedOptions.push(option);
					}
				}

				this.combo.textSelection = this.comboTextSelection;
			} else {
				this.selectedOption =
					this.filteredOptions.find(
						(x) => x.key == <number>this.index,
					) || this.defaultOption();
				this.combo.textSelection = this.comboTextSelection;
			}
		}, 1000);
	}

	ngOnChanges(changes: SimpleChanges) {
		if (changes['index'])
			this.combo.textSelection = this.comboTextSelection;
	}

	onCloseOptions() {
		setTimeout(() => {
			if (!this.inside) this.showOptions = false;
		}, 1500);
	}

	onSearchMatch(value: string): string {
		return value.replace(
			this.textSearched,
			'<span class="combo-box-option-match">' +
				this.textSearched +
				'</span>',
		);
	}

	onIsChecked(key: number): boolean {
		if (this.index == undefined) return false;

		if (this.multiselect) {
			if ((<number[]>this.index).length == 0) return false;

			return this.selectedOptions.map((x) => x.key).some((x) => x == key);
		} else {
			if (<number>this.index == undefined) return false;

			return this.selectedOption.key == key;
		}
	}

	onOptionClick(
		selectedOption: ViDropdown,
		target: EventTarget | null,
	): void {
		const currentOption: HTMLInputElement = target as HTMLInputElement;

		const id = this.configuration.buildId('asa-combo-option', this.id);

		const inputs: HTMLCollectionOf<HTMLInputElement> =
			document.getElementsByClassName(
				id,
			) as HTMLCollectionOf<HTMLInputElement>;

		const options: HTMLInputElement[] = Array.from(inputs);

		for (const option of options) {
			if (!option) {
				continue;
			}

			if (option.id == currentOption.id) {
				if (currentOption.checked) {
					continue;
				}

				selectedOption = this.defaultOption();
			}

			option.checked = false;
		}

		this.selectedOption = selectedOption;
		this.onIndexChange(selectedOption.key);
	}

	onMultiOptionClick(
		selectedOption: ViDropdown,
		target: EventTarget | null,
	): void {
		const currentOption: HTMLInputElement = target as HTMLInputElement;

		if (currentOption.checked) {
			if (
				!this.selectedOptions
					.map((x) => x.key)
					.some((x) => x == selectedOption.key)
			)
				this.selectedOptions.push(selectedOption);
		} else
			this.selectedOptions = this.selectedOptions.filter(
				(x) => x.key != selectedOption.key,
			);

		this.onIndexChange(this.selectedOptions.map((x) => x.key));
	}

	onCheckboxAll(state: boolean) {
		this.selectedOptions = state ? this.filteredOptions : [];
		this.onIndexChange(this.selectedOptions.map((x) => x.key));
	}

	private onIndexChange(value: number | number[]): void {
		this.index = value;
		this.indexChange.emit(this.index);

		if (!this.multiselect) this.showOptions = false;

		this.combo.textSelection = this.comboTextSelection;
	}

	private defaultOption(): ViDropdown {
		if (this.showOptionAll)
			return {
				key: 0,
				value: this.configuration.language.title.allOption,
			};

		return { key: undefined, value: '' };
	}
}
