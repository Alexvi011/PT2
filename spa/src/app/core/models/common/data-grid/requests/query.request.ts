import { Filter } from './filter.request';
import { SortDirectionKey } from '../enums/sort-direction.key';

export interface Query extends Filter {
	sortColumn: string;
	sortDirection: SortDirectionKey;
}
