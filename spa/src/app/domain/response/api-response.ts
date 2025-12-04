import { ApiErrorKey } from './api-error.key';

export interface ApiResponse<TData> {
	code: string;
	description: string;
	errorId: ApiErrorKey;
	data: TData | undefined;
}
