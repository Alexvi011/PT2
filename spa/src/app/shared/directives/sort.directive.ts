import { Directive, EventEmitter, Input, Output } from '@angular/core';
import { SortType } from '@core-common/data-grid/sort.type';

const sortDirection: { [key: string]: 'asc' | 'desc' | '' } = {
	asc: 'desc',
	desc: '',
	'': 'asc',
};

@Directive({
	selector: 'span[column]',
	host: {
		'[class.asc]': 'direction === "asc"',
		'[class.desc]': 'direction === "desc"',
		'(click)': 'onSorting()',
	},
})
export class SortDirective {
	@Input() column: string = '';
	@Input() direction: 'asc' | 'desc' | '' = '';

	@Output() sorting = new EventEmitter<SortType>();

	constructor() {}

	onSorting() {
		this.direction = sortDirection[this.direction] ?? '';

		const sort: SortType = {
			column: this.column,
			direction: this.direction,
		};

		this.sorting.emit(sort);
	}
}
