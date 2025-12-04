// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Access;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Access;

internal sealed class AccessRepository(Func<int, IProcExecutor> procExecutorFactory) : IAccessRepository
{
    public int UserActionId { get; set; }

    public async Task<List<AccessDto>> GetAccess(int profileId, CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.AccessGetItems, profileId);

        return await databaseProvider.GetItems<AccessDto>(cancellationToken);
    }

    public async Task<bool> IsFeatureAllowed(int profileId, short screenId, short functionId,
        CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.AccessIsFeatureAllowed, profileId, screenId, functionId);

        return await databaseProvider.ValidateData(cancellationToken);
    }
}
