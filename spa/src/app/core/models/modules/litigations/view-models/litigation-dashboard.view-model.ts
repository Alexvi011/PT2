import { GetTotalLitigationsDashboardUseCase } from '@core-use-cases/litigations/get-total-litigations-dashboard.use-case';
import { ViTotalLitigations } from '../views/total-litigations.view';
import { AppConfiguration } from '@shared/settings/app.configuration';
import { inject } from '@angular/core';
import { ScreenKey } from '@core-layout/menu/enums/screen.key';
import { FunctionType } from '@core-layout/menu/function.type';
import { AccessProvider } from '@infrastructure/providers/access.provider';
import { AlertProvider } from '@infrastructure/providers/alert.provider';
import { GetHighRiskLitigationsDashboardUseCase } from '@core-use-cases/litigations/get-high-risk-litigations-dashboard.use-case';
import { ViHighRiskLitigations } from '../views/high-risk-litigations.view';
import { GetAccountsReceivableLitigationsDashboardUseCase } from '@core-use-cases/litigations/get-accounts-receivable-litigations-dashboard-use-case';
import { ViAccountsReceivableLitigations } from '../views/accounts-receivable-litigations.view';

export class LitigationDashboardViewModel {
	private readonly access = inject(AccessProvider);
	private readonly alert = inject(AlertProvider);

	private readonly getTotals = inject(GetTotalLitigationsDashboardUseCase);
	private readonly getRisks = inject(GetHighRiskLitigationsDashboardUseCase);
	private readonly getAccounts = inject(
		GetAccountsReceivableLitigationsDashboardUseCase,
	);

	private readonly permission: FunctionType;
	readonly configuration = AppConfiguration;

	private _lastLitigationTotalItem: number = 0;
	private _lastLitigationRiskItem: number = 0;
	private _lastLitigationAccountItem: number = 0;

	litigations: ViTotalLitigations[] = [];
	risks: ViHighRiskLitigations[] = [];
	accounts: ViAccountsReceivableLitigations[] = [];

	get hasPermission(): boolean {
		return this.permission.read;
	}

	constructor() {
		this.permission = this.access.getPermissions(ScreenKey.litigation);
	}

	async onGetDashboard(): Promise<void> {
		if (!this.permission.read) {
			this.alert.warn(this.configuration.language.warn.authorization);
			return;
		}

		[this.litigations, this.risks, this.accounts] = await Promise.all([
			this.getLitigationTotals(),
			this.getLitigationRisks(),
			this.getLitigationAccounts(),
		]);

		this.calcLitigationTotals();
		this.calcLitigationRisksTotals();
		this.calcLitigationAccountTotals();
	}

	isLastLitigationTotalItem(index: number): boolean {
		return index === this._lastLitigationTotalItem;
	}

	isLastLitigationRiskItem(index: number): boolean {
		return index === this._lastLitigationRiskItem;
	}

	isLastLitigationAccountItem(index: number): boolean {
		return index === this._lastLitigationAccountItem;
	}

	private async getLitigationTotals(): Promise<ViTotalLitigations[]> {
		return this.getTotals.execute();
	}

	private async getLitigationRisks(): Promise<ViHighRiskLitigations[]> {
		return this.getRisks.execute();
	}

	private async getLitigationAccounts(): Promise<
		ViAccountsReceivableLitigations[]
	> {
		return this.getAccounts.execute();
	}

	private calcLitigationTotals() {
		const subtotalQuantity: number = this.litigations.reduce(
			(acc, item) => acc + item.subtotalQuantity,
			0,
		);

		const subtotalAmount: number = this.litigations.reduce(
			(acc, item) => acc + item.subtotalAmount,
			0,
		);

		const contingentQuantity: number = this.litigations.reduce(
			(acc, item) => acc + item.contingentQuantity,
			0,
		);

		const contingentAmount: number = this.litigations.reduce(
			(acc, item) => acc + item.contingentAmount,
			0,
		);

		const accountsQuantity: number = this.litigations.reduce(
			(acc, item) => acc + item.accountsQuantity,
			0,
		);

		const accountsAmount: number = this.litigations.reduce(
			(acc, item) => acc + item.accountsAmount,
			0,
		);

		const totals: ViTotalLitigations = {
			subject: this.configuration.language.column.totals,
			subtotalQuantity,
			subtotalAmount,
			contingentQuantity,
			contingentAmount,
			accountsQuantity,
			accountsAmount,
		};

		this._lastLitigationTotalItem = this.litigations.push(totals) - 1;
	}

	private calcLitigationRisksTotals() {
		const subtotalQuantity: number = this.risks.reduce(
			(acc, item) => acc + item.subtotalQuantity,
			0,
		);

		const subtotalAmount: number = this.risks.reduce(
			(acc, item) => acc + item.subtotalAmount,
			0,
		);

		const highRiskQuantity: number = this.risks.reduce(
			(acc, item) => acc + item.highRiskQuantity,
			0,
		);

		const highRiskAmount: number = this.risks.reduce(
			(acc, item) => acc + item.highRiskAmount,
			0,
		);

		const highRiskPercentage: number = highRiskQuantity / subtotalQuantity;

		const totals: ViHighRiskLitigations = {
			subject: this.configuration.language.column.totals,
			subtotalQuantity,
			subtotalAmount,
			highRiskQuantity,
			highRiskAmount,
			highRiskPercentage,
		};

		this._lastLitigationRiskItem = this.risks.push(totals) - 1;
	}

	private calcLitigationAccountTotals() {
		const subtotalQuantity: number = this.accounts.reduce(
			(acc, item) => acc + item.subtotalQuantity,
			0,
		);

		const subtotalAmount: number = this.accounts.reduce(
			(acc, item) => acc + item.subtotalAmount,
			0,
		);

		const totals: ViAccountsReceivableLitigations = {
			subject: this.configuration.language.column.totals,
			subtotalQuantity,
			subtotalAmount,
		};

		this._lastLitigationAccountItem = this.accounts.push(totals) - 1;
	}
}
