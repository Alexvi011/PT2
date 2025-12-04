export class ViGrid<TData> {
	private _total: number = 0;
	private _records: TData[] = [];

	get total(): number {
		return this._total;
	}
	set total(value: number) {
		this._total = value;
	}

	get records(): TData[] {
		return this._records;
	}
	set records(value: TData[]) {
		this._records = value;
	}

	constructor(init?: Partial<ViGrid<TData>>) {
		Object.assign(this, init);
	}
}
