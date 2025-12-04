import { Routes } from '@angular/router';
import { FunctionKey } from '@core-layout/menu/enums/function.key';
import { ModuleKey } from '@core-layout/menu/enums/module.key';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { RouteParamasType } from '@shared/routes/route-params.type';
import { RouteResource } from '@shared/routes/route.resource';
import { NotFound } from '@presentation-common/not-found/not-found';
import { Auth } from '@presentation-session/auth/auth';
import { Login } from '@presentation-session/login/login';
import { Home } from '@presentation-layout/home/home';
import { Profile } from '@presentation-modules/profile/profile';
import { ProfileForm } from '@presentation-modules/profile/profile-form/profile-form';
import { User } from '@presentation-modules/user/user';
import { UserForm } from '@presentation-modules/user/user-form/user-form';
import { Litigation } from '@presentation-modules/litigation/litigation';
import { LitigationCreateForm } from '@presentation-modules/litigation/litigation-create-form/litigation-create-form';
import { LitigationUpdateForm } from '@presentation-modules/litigation/litigation-update-form/litigation-update-form';
import { Corporate } from '@presentation-modules/corporate/corporate';
import { CorporateCreateForm } from '@presentation-modules/corporate/corporate-create-form/corporate-create-form';
import { CorporateUpdateForm } from '@presentation-modules/corporate/corporate-update-form/corporate-update-form';
import { Advisory } from '@presentation-modules/advisory/advisory';
import { AdvisoryCreateForm } from '@presentation-modules/advisory/advisory-create-form/advisory-create-form';
import { AdvisoryUpdateForm } from '@presentation-modules/advisory/advisory-update-form/advisory-update-form';
import { AuthGuard } from './auth.guard';

export const routes: Routes = [
	{
		path: RouteResource.path.auth,
		component: Auth,
		children: [
			{
				path: RouteResource.path.login,
				component: Login,
			},
		],
	},
	{
		path: RouteResource.path.home,
		component: Home,
		canActivate: [AuthGuard],
		data: <RouteParamasType>{
			module: ModuleKey.none,
			screen: ScreenKey.home,
			function: FunctionKey.read,
		},
		runGuardsAndResolvers: 'always',
	},

	// profiles
	{
		path: `${RouteResource.path.profiles}/${RouteResource.params.create}`,
		component: ProfileForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.configuration,
			screen: ScreenKey.profiles,
			function: FunctionKey.create,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: `${RouteResource.path.profiles}/:${RouteResource.params.update}`,
		component: ProfileForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.configuration,
			screen: ScreenKey.profiles,
			function: FunctionKey.update,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: RouteResource.path.profiles,
		component: Profile,
		canActivate: [AuthGuard],
		data: <RouteParamasType>{
			module: ModuleKey.configuration,
			screen: ScreenKey.profiles,
			function: FunctionKey.read,
		},
		runGuardsAndResolvers: 'always',
	},

	// users
	{
		path: `${RouteResource.path.users}/${RouteResource.params.create}`,
		component: UserForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.configuration,
			screen: ScreenKey.users,
			function: FunctionKey.create,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: `${RouteResource.path.users}/:${RouteResource.params.update}`,
		component: UserForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.configuration,
			screen: ScreenKey.users,
			function: FunctionKey.update,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: RouteResource.path.users,
		component: User,
		canActivate: [AuthGuard],
		data: <RouteParamasType>{
			module: ModuleKey.configuration,
			screen: ScreenKey.users,
			function: FunctionKey.read,
		},
		runGuardsAndResolvers: 'always',
	},

	// litigation
	{
		path: `${RouteResource.path.litigations}/${RouteResource.params.create}`,
		component: LitigationCreateForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.dockets,
			screen: ScreenKey.litigation,
			function: FunctionKey.create,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: `${RouteResource.path.litigations}/:${RouteResource.params.update}`,
		component: LitigationUpdateForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.dockets,
			screen: ScreenKey.litigation,
			function: FunctionKey.update,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: RouteResource.path.litigations,
		component: Litigation,
		canActivate: [AuthGuard],
		data: <RouteParamasType>{
			module: ModuleKey.dockets,
			screen: ScreenKey.litigation,
			function: FunctionKey.read,
		},
		runGuardsAndResolvers: 'always',
	},
	// corporate
	{
		path: `${RouteResource.path.corporates}/${RouteResource.params.create}`,
		component: CorporateCreateForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.dockets,
			screen: ScreenKey.corporate,
			function: FunctionKey.create,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: `${RouteResource.path.corporates}/:${RouteResource.params.update}`,
		component: CorporateUpdateForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.dockets,
			screen: ScreenKey.corporate,
			function: FunctionKey.update,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: RouteResource.path.corporates,
		component: Corporate,
		canActivate: [AuthGuard],
		data: <RouteParamasType>{
			module: ModuleKey.dockets,
			screen: ScreenKey.corporate,
			function: FunctionKey.read,
		},
		runGuardsAndResolvers: 'always',
	},
	// advisory
	{
		path: `${RouteResource.path.advisories}/${RouteResource.params.create}`,
		component: AdvisoryCreateForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.dockets,
			screen: ScreenKey.advisory,
			function: FunctionKey.create,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: `${RouteResource.path.advisories}/:${RouteResource.params.update}`,
		component: AdvisoryUpdateForm,
		canActivate: [AuthGuard],
		data: {
			module: ModuleKey.dockets,
			screen: ScreenKey.advisory,
			function: FunctionKey.update,
		},
		runGuardsAndResolvers: 'always',
	},
	{
		path: RouteResource.path.advisories,
		component: Advisory,
		canActivate: [AuthGuard],
		data: <RouteParamasType>{
			module: ModuleKey.dockets,
			screen: ScreenKey.advisory,
			function: FunctionKey.read,
		},
		runGuardsAndResolvers: 'always',
	},
	// not match
	{
		path: '**',
		component: NotFound,
		runGuardsAndResolvers: 'always',
	},
];
