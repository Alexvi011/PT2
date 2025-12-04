// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Dapper;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Litigation;

internal sealed class LitigationProcedures(
    int userActionId,
    string procedureName,
    params object[] values)
    : SharedProcBuilder, IProcBuilder
{
    public string Name => procedureName;

    public DynamicParameters SetParameters()
    {
        ProcedureParams = new DynamicParameters { RemoveUnused = true };

        switch (procedureName)
        {
            case ProcNames.LitigationGetRecords:
                AddNVarcharParam(ProcParams.Search, values[0]);
                AddNVarcharParam(ProcParams.Sorting, values[1]);
                AddSmallIntParam(ProcParams.PageNumber, values[2]);
                AddSmallIntParam(ProcParams.PageSize, values[3]);
                AddBooleanParam(ProcParams.Paging, values[4]);
                AddTotalRecordsParam();
                break;

            case ProcNames.LitigationCreateRecord:
                AddNVarcharParam(ProcParams.Alias, values[0]);
                AddSmallIntParam(ProcParams.ClasificationId, values[1]);
                AddSmallIntParam(ProcParams.SubjectId, values[2]);
                AddSmallIntParam(ProcParams.AdministrationId, values[3]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.LitigationDeleteRecord:
                AddIntParam(ProcParams.LitigationId, values[0]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.LitigationGetRecord:
                AddIntParam(ProcParams.LitigationId, values[0]);
                break;

            case ProcNames.LitigationUpdateRecord:
                AddIntParam(ProcParams.LitigationId, values[0]);
                AddSmallIntParam(ProcParams.StatusId, values[1]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.LitigationGetIdentificationRecord:
            case ProcNames.LitigationGetRemediesRecords:
                AddIntParam(ProcParams.LitigationId, values[0]);
                break;

            case ProcNames.LitigationCreateIdentificationRecord:
                AddIntParam(ProcParams.LitigationId, values[0]);
                AddSmallIntParam(ProcParams.PersonTypeId, values[1]);
                AddNVarcharParam(ProcParams.Name, values[2]);
                AddNVarcharParam(ProcParams.Paternal, values[3]);
                AddNVarcharParam(ProcParams.Maternal, values[4]);
                AddSmallIntParam(ProcParams.RequestingAreaId, values[5]);
                AddNVarcharParam(ProcParams.Number, values[6]);
                AddDecimalParam(ProcParams.Amount, values[7]);
                AddDecimalParam(ProcParams.MaxAmount, values[8]);
                AddSmallIntParam(ProcParams.RiskId, values[9]);
                AddDateTimeParam(ProcParams.ValidFrom, values[10]);
                AddDateTimeParam(ProcParams.ValidTo, values[11]);
                AddNVarcharParam(ProcParams.Purpose, values[12]);
                AddBooleanParam(ProcParams.HasAgreement, values[13]);
                AddNVarcharParam(ProcParams.Agreement, values[14]);
                AddNVarcharParam(ProcParams.Authority, values[15]);
                AddNVarcharParam(ProcParams.Description, values[16]);
                AddSmallIntParam(ProcParams.ContractTypeId, values[17]);
                AddSmallIntParam(ProcParams.InterventionTypeId, values[18]);
                AddIntParam(ProcParams.TaxEntityId, values[19]);
                AddIntParam(ProcParams.ResponsibleId, values[20]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.LitigationUpdateIdentificationRecord:
                AddIntParam(ProcParams.LitigationId, values[0]);
                AddIntParam(ProcParams.IdentificationId, values[1]);
                AddSmallIntParam(ProcParams.PersonTypeId, values[2]);
                AddNVarcharParam(ProcParams.Name, values[3]);
                AddNVarcharParam(ProcParams.Paternal, values[4]);
                AddNVarcharParam(ProcParams.Maternal, values[5]);
                AddSmallIntParam(ProcParams.RequestingAreaId, values[6]);
                AddNVarcharParam(ProcParams.Number, values[7]);
                AddDecimalParam(ProcParams.Amount, values[8]);
                AddDecimalParam(ProcParams.MaxAmount, values[9]);
                AddSmallIntParam(ProcParams.RiskId, values[10]);
                AddDateTimeParam(ProcParams.ValidFrom, values[11]);
                AddDateTimeParam(ProcParams.ValidTo, values[12]);
                AddNVarcharParam(ProcParams.Purpose, values[13]);
                AddBooleanParam(ProcParams.HasAgreement, values[14]);
                AddNVarcharParam(ProcParams.Agreement, values[15]);
                AddNVarcharParam(ProcParams.Authority, values[16]);
                AddNVarcharParam(ProcParams.Description, values[17]);
                AddSmallIntParam(ProcParams.ContractTypeId, values[18]);
                AddSmallIntParam(ProcParams.InterventionTypeId, values[19]);
                AddIntParam(ProcParams.TaxEntityId, values[20]);
                AddIntParam(ProcParams.ResponsibleId, values[21]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.LitigationCreateRemedyRecord:
                AddIntParam(ProcParams.LitigationId, values[0]);
                AddNVarcharParam(ProcParams.Appeal, values[1]);
                AddSmallIntParam(ProcParams.JudicialAuthorityId, values[2]);
                AddNVarcharParam(ProcParams.Number, values[3]);
                AddNVarcharParam(ProcParams.ProceduralStatus, values[4]);
                AddDateTimeParam(ProcParams.ResolutionDate, values[5]);
                AddUserActionIdParam(userActionId);
                break;
        }

        return ProcedureParams;
    }
}
