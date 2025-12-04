// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Litigation;
using Domain.Models.Litigation.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Litigation;

internal sealed class LitigationRepository(Func<int, IProcExecutor> procExecutorFactory) : ILitigationRepository
{
    public int UserActionId { get; set; }

    public async Task<ViGrid<ViLitigation>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetRecords, queryFilter, true);

        return await databaseProvider.GetPaginatedItems<ViLitigation>(cancellationToken);
    }

    public async Task<ViLitigationDetail?> GetRecordById(int litigationId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetRecord, litigationId);

        return await databaseProvider.GetItem<ViLitigationDetail>(cancellationToken);
    }

    public async Task<int> CreateRecord(string casefile, short clasificationId, short subjectId, short administrationId, CancellationToken cancellationToken)
    {
        if (clasificationId <= 0 || subjectId <= 0 || string.IsNullOrWhiteSpace(casefile))
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationCreateRecord, casefile, clasificationId, subjectId, administrationId);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<bool> UpdateRecord(int litigationId, short statusId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationUpdateRecord, litigationId, statusId);

        return await databaseProvider.UpdateItem(cancellationToken);
    }

    public async Task<bool> DeleteRecord(int litigationId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationDeleteRecord, litigationId);

        return await databaseProvider.DeleteItem(cancellationToken);
    }

    public async Task<ViIdentificationDetail?> GetIdentificationRecordById(int litigationId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetIdentificationRecord, litigationId);

        return await databaseProvider.GetItem<ViIdentificationDetail>(cancellationToken);
    }

    public async Task<int> CreateIdentificationRecord(
        int litigationId,
        short personTypeId,
        string name,
        string paternal,
        string maternal,
        short requestingAreaId,
        string number,
        decimal amount,
        decimal maxAmount,
        short riskId,
        DateTime validFrom,
        DateTime validTo,
        string purpose,
        bool hasAgreement,
        string agreement,
        string authority,
        string description,
        short contractTypeId,
        short interventionTypeId,
        int taxEntityId,
        int responsibleId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationCreateIdentificationRecord,
            litigationId,
            personTypeId,
            name,
            paternal,
            maternal,
            requestingAreaId,
            number,
            amount,
            maxAmount,
            riskId,
            validFrom,
            validTo,
            purpose,
            hasAgreement,
            agreement,
            authority,
            description,
            contractTypeId,
            interventionTypeId,
            taxEntityId,
            responsibleId);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<bool> UpdateIdentificationRecord(
        int litigationId,
        int identificationId,
        short personTypeId,
        string name,
        string paternal,
        string maternal,
        short requestingAreaId,
        string number,
        decimal amount,
        decimal maxAmount,
        short riskId,
        DateTime validFrom,
        DateTime validTo,
        string purpose,
        bool hasAgreement,
        string agreement,
        string authority,
        string description,
        short contractTypeId,
        short interventionTypeId,
        int taxEntityId,
        int responsibleId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0 || identificationId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationUpdateIdentificationRecord,
            litigationId,
            identificationId,
            personTypeId,
            name,
            paternal,
            maternal,
            requestingAreaId,
            number,
            amount,
            maxAmount,
            riskId,
            validFrom,
            validTo,
            purpose,
            hasAgreement,
            agreement,
            authority,
            description,
            contractTypeId,
            interventionTypeId,
            taxEntityId,
            responsibleId);

        return await databaseProvider.UpdateItem(cancellationToken);
    }

    public async Task<List<ViRemedyDetail>> GetRemediesRecords(int litigationId, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return [];

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetRemediesRecords, litigationId);

        return await databaseProvider.GetItems<ViRemedyDetail>(cancellationToken);
    }

    public async Task<int> CreateRemedyRecord(
        int litigationId,
        string appeal,
        short judicialAuthorityId,
        string number,
        string proceduralStatus,
        DateTime resolutionDate, CancellationToken cancellationToken)
    {
        if (litigationId <= 0)
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationCreateRemedyRecord,
            litigationId,
            appeal,
            judicialAuthorityId,
            number,
            proceduralStatus,
            resolutionDate);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<List<ViTotalLitigations>> GetTotalLitigationsDashboard(CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetTotalDashboard);

        return await databaseProvider.GetItems<ViTotalLitigations>(cancellationToken);
    }

    public async Task<List<ViHighRiskLitigations>> GetHighRiskLitigationsDashboard(CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetHighRiskDashboard);

        return await databaseProvider.GetItems<ViHighRiskLitigations>(cancellationToken);
    }

    public async Task<List<ViAccountsReceivableLitigations>> GetAccountsReceivableLitigationsDashboard(CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.LitigationGetAccountsReceivableDashboard);

        return await databaseProvider.GetItems<ViAccountsReceivableLitigations>(cancellationToken);
    }
}
