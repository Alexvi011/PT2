export type TableType = {
	property: string;
	name: string;
	type:
		| 'boolean'
		| 'string'
		| 'integer'
		| 'decimal'
		| 'rational'
		| 'currency'
		| 'date'
		| 'time'
		| 'datetime';
	cssAlignment: string;
	note: string;
	show: boolean;
	canSorted: boolean;
	canExported: boolean;
};
