import { AppSettings } from '@shared/settings/app.settings';

export const StorageResource = {
	authToken: `${AppSettings.acronym}-auth-token`,
	menu: `${AppSettings.acronym}-menu`,
	access: `${AppSettings.acronym}-access`,
	module: `${AppSettings.acronym}-module`,
	screen: `${AppSettings.acronym}-screen`,
	theme: `${AppSettings.acronym}-theme`,
	sidebarIsCollapsed: `${AppSettings.acronym}-sidebar-is-collapsed`,
};
