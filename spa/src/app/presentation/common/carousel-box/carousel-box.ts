import { Component, Input } from '@angular/core';
import { NgbCarouselModule } from '@ng-bootstrap/ng-bootstrap';

@Component({
	selector: 'app-carousel-box',
	imports: [NgbCarouselModule],
	templateUrl: './carousel-box.html',
	styleUrl: './carousel-box.css',
})
export class CarouselBox {
	@Input() images: any[] = [];
	@Input() showArrows: boolean = true;
	@Input() showIndicators: boolean = true;
	@Input() pauseOnHover: boolean = true;
}
