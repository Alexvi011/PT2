// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Dapper;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Profile;

internal sealed class ProfileProcedures(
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
            case ProcNames.ProfileGetRecords:
                AddNVarcharParam(ProcParams.Search, values[0]);
                AddNVarcharParam(ProcParams.Sorting, values[1]);
                AddSmallIntParam(ProcParams.PageNumber, values[2]);
                AddSmallIntParam(ProcParams.PageSize, values[3]);
                AddBooleanParam(ProcParams.Paging, values[4]);

                AddTotalRecordsParam();
                break;

            case ProcNames.ProfileGetRecord:
            case ProcNames.ProfileIsInUse:
                AddIntParam(ProcParams.ProfileId, values[0]);
                break;

            case ProcNames.ProfileCreateRecord:
                AddNVarcharParam(ProcParams.Name, values[0]);
                AddNVarcharParam(ProcParams.Description, values[1]);
                AddNVarcharParam(ProcParams.JsonForm, values[2]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.ProfileUpdateRecord:
                AddIntParam(ProcParams.ProfileId, values[0]);
                AddNVarcharParam(ProcParams.Name, values[1]);
                AddNVarcharParam(ProcParams.Description, values[2]);
                AddNVarcharParam(ProcParams.JsonForm, values[3]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.ProfileDeleteRecord:
                AddIntParam(ProcParams.ProfileId, values[0]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.ProfileIsNameInUse:
                AddIntParam(ProcParams.ProfileId, values[0]);
                AddNVarcharParam(ProcParams.Name, values[1]);
                break;
        }

        return ProcedureParams;
    }
}
