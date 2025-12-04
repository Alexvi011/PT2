import { AfterContentInit, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { NgbModal, NgbNavModule } from '@ng-bootstrap/ng-bootstrap';
import { Breadcrumb } from '@presentation-layout/breadcrumb/breadcrumb';
import { RouteResource } from '@shared/routes/route.resource';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { SpinnerProvider } from '@infrastructure/providers/spinner.provider';
import { LitigationUpdateFormViewModel } from '@core-modules/litigations/view-models/litigation-update-form.view-model';
import { IdentificationTab } from './identification-tab/identification-tab';
import { TaxEntityTab } from './tax-entity-tab/tax-entity-tab';
import { ProcedureTab } from './procedure-tab/procedure-tab';
import { LawsuitTab } from './lawsuit-tab/lawsuit-tab';
import { JudicialActionTab } from './judicial-action-tab/judicial-action-tab';
import { RemedyTab } from './remedy-tab/remedy-tab';
import { ResolutionTab } from './resolution-tab/resolution-tab';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { ModalConfirm } from '@presentation-common/modal-confirm/modal-confirm';

@Component({
	selector: 'app-litigation-update-form',
	imports: [
		Skeleton,
		FormsModule,
		NgbNavModule,
		Breadcrumb,
		IdentificationTab,
		TaxEntityTab,
		ProcedureTab,
		LawsuitTab,
		JudicialActionTab,
		RemedyTab,
		ResolutionTab,
		ModalConfirm,
	],
	providers: [LitigationUpdateFormViewModel],
	templateUrl: './litigation-update-form.html',
	styleUrl: './litigation-update-form.css',
})
export class LitigationUpdateForm implements AfterContentInit {
	private readonly router = inject(Router);
	private readonly route = inject(ActivatedRoute);
	private readonly spinner = inject(SpinnerProvider);
	private readonly modal = inject(NgbModal);

	readonly viewModel = inject(LitigationUpdateFormViewModel);

	readonly configuration = AppConfiguration;

	record: any = { subjectId: 3, administrationId: 2 };

	tabs: ViDropdown[] = [];

	tabActiveId = 1;

	get path(): string {
		return RouteResource.path.litigations;
	}

	constructor() {}

	ngAfterContentInit(): void {
		this.viewModel.litigationId = Number(
			this.route.snapshot.paramMap.get(RouteResource.params.update),
		);

		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		this.record = await this.viewModel.onGetLitigation();

		this.tabs = this.viewModel.getTabs(
			this.record.subjectId,
			this.record.administrationId,
		);
	}

	onOpenModal(modal: any): void {
		this.modal.open(modal, {
			centered: true,
			backdrop: 'static',
			keyboard: false,
		});
	}

	async onCloseCasefile(): Promise<void> {
		try {
			this.spinner.onIsVisible(true);

			const result = await this.viewModel.onCloseLitigation();

			if (result) {
				this.router.navigate([this.path]);
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}

	async onConcludeCasefile(): Promise<void> {
		try {
			this.spinner.onIsVisible(true);

			const result = await this.viewModel.onConcludeLitigation();

			if (result) {
				this.router.navigate([this.path]);
			}
		} finally {
			this.spinner.onIsVisible(false);
		}
	}
}
