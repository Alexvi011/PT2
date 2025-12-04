import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NavigationExtras, Router } from '@angular/router';
import { GridViewModel } from '@core-common/data-grid/view-models/grid.view-model';
import { SortDirective } from '@shared/directives/sort.directive';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { Subscription, fromEvent, distinctUntilChanged } from 'rxjs';
import { map, debounceTime } from 'rxjs/operators';
import { ModalConfirm } from '@presentation-common/modal-confirm/modal-confirm';
import { RouteResource } from '@shared/routes/route.resource';
import {
	NgbModal,
	NgbPagination,
	NgbTooltip,
} from '@ng-bootstrap/ng-bootstrap';
import {
	AfterContentInit,
	Component,
	EventEmitter,
	inject,
	Input,
	OnDestroy,
	Output,
	QueryList,
	ViewChildren,
} from '@angular/core';

@Component({
	selector: 'app-data-grid',
	imports: [
		FormsModule,
		NgbTooltip,
		NgbPagination,
		DatePipe,
		CurrencyPipe,
		DecimalPipe,
		SortDirective,
		ModalConfirm,
	],
	templateUrl: './data-grid.html',
	styleUrl: './data-grid.css',
})
export class DataGrid implements AfterContentInit, OnDestroy {
	@ViewChildren(SortDirective) sortColumns!: QueryList<SortDirective>;

	@Input() controller!: GridViewModel;

	@Output() querying: EventEmitter<void> = new EventEmitter();
	@Output() delete: EventEmitter<number> = new EventEmitter();

	private subscription: Subscription | undefined;

	private readonly router = inject(Router);
	private readonly modal = inject(NgbModal);

	readonly configuration = AppConfiguration;

	get showColumnActions(): boolean {
		return (
			this.controller.permissions.detail ||
			this.controller.permissions.update ||
			this.controller.permissions.delete
		);
	}

	constructor() {}

	ngAfterContentInit(): void {
		setTimeout(() => {
			this.controller.sortColumns = this.sortColumns;

			const searchQuery: HTMLElement | null =
				document.getElementById('search-query');

			if (searchQuery === null) {
				return;
			}

			this.subscription = fromEvent(searchQuery, 'keyup')
				.pipe(
					map((event: any) => event.target.value),
					debounceTime(this.configuration.settings.preventSearchFor),
					distinctUntilChanged(),
				)
				.subscribe((text: string) => {
					this.controller.search = text;
					this.onQuerying();
				});
		}, 250);
	}

	ngOnDestroy(): void {
		if (this.subscription) {
			this.subscription.unsubscribe();
		}
	}

	onOpenModal(modal: any): void {
		this.modal.open(modal, {
			centered: true,
			backdrop: 'static',
			keyboard: false,
		});
	}

	onQuerying(
		changePageSize: boolean = true,
		search: string | undefined = undefined,
	) {
		if (search != undefined) {
			this.controller.search = search;
		}

		if (changePageSize) {
			this.controller.pageNumber = 1;
		}

		this.querying.emit();
	}

	onDetail() {
		if (this.controller.permissions.detail) {
			this.onNavigate(
				`${this.controller.urlBase}/${this.controller.item.id}`,
				{
					queryParams: { disabled: true },
				},
			);
		}
	}

	onCreate() {
		if (this.controller.permissions.create) {
			this.router.navigate([
				`${this.controller.urlBase}/${RouteResource.params.create}`,
			]);
		}
	}

	onUpdate() {
		if (this.controller.permissions.update) {
			this.onNavigate(this.controller.urlBase, this.controller.item.id);
		}
	}

	onDelete() {
		if (this.controller.permissions.delete) {
			this.delete.emit(this.controller.item.id);
		}
	}

	onMouseEnter(item: any) {
		this.controller.item = item;
	}

	private onNavigate(path: string, extras?: NavigationExtras) {
		this.router.navigate([path, extras]);
	}
}
