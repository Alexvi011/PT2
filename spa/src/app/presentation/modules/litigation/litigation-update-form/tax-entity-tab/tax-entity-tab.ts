import { AfterContentInit, Component, inject, Input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TaxEntityTabViewModel } from '@core-modules/litigations/view-models/tax-entity-tab.view-model';
import { ViLitigationDetail } from '@core-modules/litigations/views/litigation-detail.view';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { ButtonConfirm } from '@presentation-common/button-confirm/button-confirm';
import { ComboBox } from '@presentation-common/combo-box/combo-box';
import { Skeleton } from '@presentation-common/skeleton/skeleton';
import { AppConfiguration } from '@shared/settings/app.configuration';

@Component({
	selector: 'app-tax-entity-tab',
	imports: [
		Skeleton,
		FormsModule,
		ButtonConfirm,
		ComboBox,
		NgbAccordionModule,
	],
	providers: [TaxEntityTabViewModel],
	templateUrl: './tax-entity-tab.html',
	styleUrl: './tax-entity-tab.css',
})
export class TaxEntityTab implements AfterContentInit {
	@Input() litigation: ViLitigationDetail | undefined;

	readonly configuration = AppConfiguration;

	readonly viewModel = inject(TaxEntityTabViewModel);

	detail: any[] = [
		{
			id: 1,
			taxId: 'rfc',
			fullname: 'razon social',
			address: 'la dirección',
			legalRepresentatives: [
				{
					id: 1,
					key: 'identificacion',
					name: 'representante legal',
				},
				{
					id: 2,
					key: 'identificacion',
					name: 'representante legal',
				},
				{
					id: 3,
					key: 'identificacion',
					name: 'representante legal',
				},
			],
		},
	];
	record: any = { legalRepresentatives: [] };

	showForm: boolean = false;

	constructor() {}

	ngAfterContentInit(): void {
		void this.onGetDetail();
	}

	private async onGetDetail(): Promise<void> {
		if (!this.litigation) {
			return;
		}

		await this.viewModel.onGetDropdowns();

		// obtener el detalle de las personas fiscales
	}

	onSave() {}

	onCancel() {
		this.record = { legalRepresentatives: [] };
		this.showForm = false;
	}

	onAddLegalRepresentative(key: string, name: string) {
		this.record.legalRepresentatives.push({
			key,
			name,
		});
	}

	onRemoveLegalRepresentative(key: string) {
		this.record.legalRepresentatives =
			this.record.legalRepresentatives.filter((x: any) => x.key !== key);
	}
}
