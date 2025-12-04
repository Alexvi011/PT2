import { Component } from '@angular/core';
import { NotLoaded } from '@presentation-common/not-loaded/not-loaded';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { LitigationDashboard } from '@presentation-modules/litigation/litigation-dashboard/litigation-dashboard';

@Component({
	selector: 'app-home',
	imports: [Skeleton, NotLoaded, LitigationDashboard],
	templateUrl: './home.html',
	styleUrl: './home.css',
})
export class Home {
	constructor() {}
}
