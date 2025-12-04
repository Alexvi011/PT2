import { TableType } from '@core-common/data-grid/table.type';

export const ProfileDataGrid: TableType[] = [
	{
		property: 'id',
		name: 'Id',
		type: 'integer',
		cssAlignment: 'text-center',
		note: 'Identificador',
		show: false,
		canSorted: false,
		canExported: true,
	},
	{
		property: 'name',
		name: 'Nombre',
		type: 'string',
		cssAlignment: 'text-start',
		note: 'Nombre del perfil',
		show: true,
		canSorted: true,
		canExported: true,
	},
	{
		property: 'description',
		name: 'Descripción',
		type: 'string',
		cssAlignment: 'text-start',
		note: 'Descripción del perfil',
		show: true,
		canSorted: true,
		canExported: true,
	},
];
