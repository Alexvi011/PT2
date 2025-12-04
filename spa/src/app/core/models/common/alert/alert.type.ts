import { AlertKey } from './alert.key';

export type AlertType = {
	type: AlertKey;
	message: string;
	keepRouting?: boolean;
};
