const Controllers = {
	session: 'session',
	home: 'home',
	profiles: 'profiles',
	users: 'users',
	litigations: 'litigations',
	instruments: 'instruments',
};

export const ApiRoutes = {
	session: {
		login: `v1/${Controllers.session}`,
	},
	home: {
		menu: `v1/${Controllers.home}/menu`,
		permissions: `v1/${Controllers.home}/permissions`,
	},
	profiles: {
		getAll: `v1/${Controllers.profiles}`,
		getById: `v1/${Controllers.profiles}/{0}`,
		create: `v1/${Controllers.profiles}`,
		update: `v1/${Controllers.profiles}/{0}`,
		delete: `v1/${Controllers.profiles}/{0}`,
		dropdown: `v1/${Controllers.profiles}/dropdown`,
	},
	users: {
		getAll: `v1/${Controllers.users}`,
		getById: `v1/${Controllers.users}/{0}`,
		create: `v1/${Controllers.users}`,
		update: `v1/${Controllers.users}/{0}`,
		delete: `v1/${Controllers.users}/{0}`,
		dropdown: `v1/${Controllers.users}/dropdown`,
		validate: `v1/${Controllers.users}/{0}/validate`,
	},
	litigations: {
		getAll: `v1/${Controllers.litigations}`,
		getById: `v1/${Controllers.litigations}/{0}`,
		create: `v1/${Controllers.litigations}`,
		delete: `v1/${Controllers.litigations}/{0}`,
		close: `v1/${Controllers.litigations}/{0}/close`,
		conclude: `v1/${Controllers.litigations}/{0}/conclude`,
		totalDashboard: `v1/${Controllers.litigations}/dashboard/total`,
		riskDashboard: `v1/${Controllers.litigations}/dashboard/risk`,
		accountDashboard: `v1/${Controllers.litigations}/dashboard/accounts`,
		identification: {
			getById: `v1/${Controllers.litigations}/{0}/identifications`,
			create: `v1/${Controllers.litigations}/{0}/identifications`,
			update: `v1/${Controllers.litigations}/{0}/identifications/{1}`,
		},
		remedy: {
			getAll: `v1/${Controllers.litigations}/{0}/remedies`,
			create: `v1/${Controllers.litigations}/{0}/remedies`,
		},
	},
	instruments: {
		getAll: `v1/${Controllers.instruments}`,
		getById: `v1/${Controllers.instruments}/{0}`,
		create: `v1/${Controllers.instruments}`,
		delete: `v1/${Controllers.instruments}/{0}`,
		generalInformation: {
			create: `v1/${Controllers.instruments}/{0}/generalInformation`,
			getById: `v1/${Controllers.instruments}/{0}/generalInformation`,
		},
	},
};
