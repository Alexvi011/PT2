// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Dapper;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.User;

internal sealed class UserProcedures(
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
            case ProcNames.UserGetRecords:
                AddNVarcharParam(ProcParams.Search, values[0]);
                AddNVarcharParam(ProcParams.Sorting, values[1]);
                AddSmallIntParam(ProcParams.PageNumber, values[2]);
                AddSmallIntParam(ProcParams.PageSize, values[3]);
                AddBooleanParam(ProcParams.Paging, values[4]);
                AddTotalRecordsParam();
                break;

            case ProcNames.UserGetRecord:
                AddIntParam(ProcParams.UserId, values[0]);
                break;

            case ProcNames.UserCreateRecord:
                AddIntParam(ProcParams.EmployeeNumber, values[0]);
                AddSmallIntParam(ProcParams.DependencyId, values[1]);
                AddNVarcharParam(ProcParams.Name, values[2]);
                AddNVarcharParam(ProcParams.Paternal, values[3]);
                AddNVarcharParam(ProcParams.Maternal, values[4]);
                AddNVarcharParam(ProcParams.Username, values[5]);
                AddIntParam(ProcParams.ProfileId, values[6]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.UserUpdateRecord:
                AddIntParam(ProcParams.UserId, values[0]);
                AddIntParam(ProcParams.ProfileId, values[1]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.UserDeleteRecord:
                AddIntParam(ProcParams.UserId, values[0]);
                AddUserActionIdParam(userActionId);
                break;

            case ProcNames.UserIsUsernameInUse:
                AddNVarcharParam(ProcParams.Username, values[0]);
                break;
        }

        return ProcedureParams;
    }
}
