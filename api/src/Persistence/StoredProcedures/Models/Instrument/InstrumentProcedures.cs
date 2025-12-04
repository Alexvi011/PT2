// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Dapper;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Instrument;

internal sealed class InstrumentProcedures(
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
            case ProcNames.InstrumentGetRecords:
                AddNVarcharParam(ProcParams.Search, values[0]);
                AddNVarcharParam(ProcParams.Sorting, values[1]);
                AddSmallIntParam(ProcParams.PageNumber, values[2]);
                AddSmallIntParam(ProcParams.PageSize, values[3]);
                AddBooleanParam(ProcParams.Paging, values[4]);
                AddTotalRecordsParam();
                break;

            case ProcNames.InstrumentGetRecord:
            case ProcNames.InstrumentGetGeneralInformationRecord:
                AddIntParam(ProcParams.InstrumentId, values[0]);
                break;

            case ProcNames.InstrumentCreateRecord:
                AddNVarcharParam(ProcParams.Name, values[0]);
                AddNVarcharParam(ProcParams.Paternal, values[1]);
                AddNVarcharParam(ProcParams.Maternal, values[2]);
                AddBooleanParam(ProcParams.MoralityPerson, values[3]);
                AddNVarcharParam(ProcParams.SocialReason, values[4]);
                AddDateParam(ProcParams.Date, values[5]);
                AddSmallIntParam(ProcParams.CommunicationTypeId, values[6]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.InstrumentCreateGeneralInformationRecord:
                AddIntParam(ProcParams.InstrumentId, values[0]);
                AddNVarcharParam(ProcParams.InstrumentName, values[1]);
                AddDateParam(ProcParams.DateSignature, values[2]);
                AddDateParam(ProcParams.InitialValidity, values[3]);
                AddDateParam(ProcParams.FinalValidity, values[4]);
                AddBooleanParam(ProcParams.EarlyTermination, values[5]);
                AddDateParam(ProcParams.EndDate, values[6]);
                AddSmallIntParam(ProcParams.InstrumentTypeId, values[7]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.InstrumentDeleteRecord:
                AddIntParam(ProcParams.InstrumentId, values[0]);
                AddUserActionIdParam(userActionId);
                break;
        }

        return ProcedureParams;
    }
}
