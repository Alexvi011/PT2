// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Litigation.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Domain.Models.Litigation;

public interface ILitigationRepository
{
    Task<ViGrid<ViLitigation>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken);

    Task<ViLitigationDetail?> GetRecordById(int litigationId, CancellationToken cancellationToken);

    Task<int> CreateRecord(string casefile, short clasificationId, short subjectId, short administrationId, CancellationToken cancellationToken);

    Task<bool> UpdateRecord(int litigationId, short statusId, CancellationToken cancellationToken);

    Task<bool> DeleteRecord(int litigationId, CancellationToken cancellationToken);

    Task<ViIdentificationDetail?> GetIdentificationRecordById(int litigationId, CancellationToken cancellationToken);

    Task<int> CreateIdentificationRecord(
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
        int responsibleId, CancellationToken cancellationToken);

    Task<bool> UpdateIdentificationRecord(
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
        int responsibleId, CancellationToken cancellationToken);

    Task<List<ViRemedyDetail>> GetRemediesRecords(int litigationId, CancellationToken cancellationToken);

    Task<int> CreateRemedyRecord(
        int litigationId,
        string appeal,
        short judicialAuthorityId,
        string number,
        string proceduralStatus,
        DateTime resolutionDate, CancellationToken cancellationToken);

    Task<List<ViTotalLitigations>> GetTotalLitigationsDashboard(CancellationToken cancellationToken);

    Task<List<ViHighRiskLitigations>> GetHighRiskLitigationsDashboard(CancellationToken cancellationToken);

    Task<List<ViAccountsReceivableLitigations>> GetAccountsReceivableLitigationsDashboard(CancellationToken cancellationToken);
}
