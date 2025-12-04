// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Dapper;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Access;

internal sealed class AccessProcedures(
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
            case ProcNames.AccessGetItems:
                AddIntParam(ProcParams.ProfileId, values[0]);
                break;

            case ProcNames.AccessIsFeatureAllowed:
                AddIntParam(ProcParams.ProfileId, values[0]);
                AddSmallIntParam(ProcParams.ScreenId, values[1]);
                AddSmallIntParam(ProcParams.FunctionId, values[2]);
                break;
        }

        return ProcedureParams;
    }
}
