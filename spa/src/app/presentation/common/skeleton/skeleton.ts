import { Component, Input } from '@angular/core';
import { SkeletonKey } from '@core-common/skeleton/skeleton.key';
import { NgxSkeletonLoaderComponent } from 'ngx-skeleton-loader';

@Component({
	selector: 'app-skeleton',
	imports: [NgxSkeletonLoaderComponent],
	templateUrl: './skeleton.html',
})
export class Skeleton {
	@Input() type: SkeletonKey = SkeletonKey.none;
}
