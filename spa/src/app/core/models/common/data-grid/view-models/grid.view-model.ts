import { SortDirective } from '@shared/directives/sort.directive';
import { SortDirectionKey } from '../enums/sort-direction.key';
import { ViGrid } from '../views/grid.view';
import { SortType } from '../sort.type';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { QueryList } from '@angular/core';
import { TableType } from '../table.type';
import { FunctionType } from '@core-layout/menu/function.type';
import { Query } from '../requests/query.request';

export class GridViewModel {
	readonly configuration = AppConfiguration;

	private _search: string;
	get search(): string {
		return this._search;
	}
	set search(value: string) {
		this._search = value;
	}

	private _sortColumns: QueryList<SortDirective>;
	get sortColumns(): QueryList<SortDirective> {
		return this._sortColumns;
	}
	set sortColumns(value: QueryList<SortDirective>) {
		this._sortColumns = value;
	}

	private _sortIco: string;
	get sortIco(): string {
		return this._sortIco;
	}
	private set sortIco(value: string) {
		this._sortIco = value;
	}

	private _sortColumn: string;
	get sortColumn(): string {
		return this._sortColumn;
	}

	private _sortDirection: string;
	get sortDirection(): SortDirectionKey {
		switch (this._sortDirection) {
			case 'asc':
				return SortDirectionKey.asc;
			case 'desc':
				return SortDirectionKey.desc;
			default:
				return SortDirectionKey.none;
		}
	}

	private _rows: any[];
	get rows(): any[] {
		return this._rows;
	}
	private set rows(value: any[]) {
		this._rows = value;
	}

	private _total: number;
	get total(): number {
		return this._total;
	}
	private set total(value: number) {
		this._total = value;
	}

	get anyRows(): boolean {
		return this._rows.length > 0;
	}

	private _pageSizes: number[];
	get pageSizes(): number[] {
		return this._pageSizes;
	}
	private set pageSizes(value: number[]) {
		this._pageSizes = value;
	}

	private _pageSize: number;
	get pageSize(): number {
		return this._pageSize;
	}
	private set pageSize(value: number) {
		this._pageSize = value;
	}

	private _maxSize: number;
	get maxSize(): number {
		return this._maxSize;
	}
	private set maxSize(value: number) {
		this._maxSize = value;
	}

	private _prevNextBtnEnabled: boolean;
	get prevNextBtnEnabled(): boolean {
		return this._prevNextBtnEnabled;
	}
	private set prevNextBtnEnabled(value: boolean) {
		this._prevNextBtnEnabled = value;
	}

	private _firstLastBtnEnabled: boolean;
	get firstLastBtnEnabled(): boolean {
		return this._firstLastBtnEnabled;
	}
	private set firstLastBtnEnabled(value: boolean) {
		this._firstLastBtnEnabled = value;
	}

	private _pageNumber: number;
	get pageNumber(): number {
		return this._pageNumber;
	}
	set pageNumber(value: number) {
		this._pageNumber = value;
	}

	private _item: any;
	get item(): any {
		return this._item;
	}
	set item(value: any) {
		this._item = value;
	}

	get legend() {
		const end = this._pageNumber * this._pageSize;

		const lowerLimit =
			this.total == 0 ? 0 : (this._pageNumber - 1) * this._pageSize + 1;

		const upperLimit = end > this.total ? end - (end - this.total) : end;

		return `Consulta: ${lowerLimit} al ${upperLimit} de ${this.total}`;
	}

	get paging(): Query {
		return {
			search: this.search,
			pageNumber: this.pageNumber,
			pageSize: this.pageSize,
			sortColumn: this.sortColumn,
			sortDirection: this.sortDirection,
		};
	}
	private set paging(value: Query) {
		this._search = value.search;
		this._sortColumn = value.sortColumn;
		this._pageNumber = value.pageNumber;
		this._pageSize = value.pageSize;

		switch (value.sortDirection) {
			case SortDirectionKey.asc:
				this._sortDirection = 'asc';
				break;
			case SortDirectionKey.desc:
				this._sortDirection = 'desc';
				break;
			default:
				this._sortDirection = '';
				break;
		}
	}

	constructor(
		public entityConfig: TableType[],
		public permissions: FunctionType,
		public readonly urlBase: string,
	) {
		this.entityConfig = this.entityConfig.filter((x) => x.show) || [];
		this.urlBase = urlBase || '';

		this._sortColumns = new QueryList<SortDirective>();
		this._rows = [];
		this._total = 0;

		this._search = '';
		this._sortColumn = '';
		this._sortDirection = '';
		this._pageNumber = this.configuration.settings.grid.pageIndex;
		this._pageSize = this.configuration.settings.grid.pageSize;
		this._item = 0;

		this._sortIco = '';

		this._prevNextBtnEnabled =
			this.configuration.settings.grid.showPreNextButtons;
		this._firstLastBtnEnabled =
			this.configuration.settings.grid.showFirstLastButtons;
		this._pageSizes = this.configuration.settings.grid.pageSizes || [];
		this._maxSize = this.configuration.settings.grid.pageMaxButtons;
	}

	information<T>(data: ViGrid<T> | undefined) {
		if (data == undefined) {
			this.rows = [];
			this.total = 0;
			return;
		}

		this.rows = data.records || [];
		this.total = data.total || 0;
	}

	onReset() {
		this._pageNumber = this.configuration.settings.grid.pageIndex;
		this._pageSize = this.configuration.settings.grid.pageSize;
		this._search = '';
		this._sortIco = '';

		this.onSort({ column: '', direction: '' });
	}

	onSort(sort: SortType) {
		for (const item of this._sortColumns) {
			if (item.column !== sort.column) {
				item.direction = '';
			}
		}

		this._sortDirection = sort.direction;
		this._sortColumn = sort.direction == '' ? '' : sort.column;

		this._sortIco = sort.column + sort.direction;
	}
}
