// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Home;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Home;

internal sealed class HomeRepository(Func<int, IProcExecutor> procExecutorFactory) : IHomeRepository
{
    public async Task<List<MenuDto>> GetMenu(int profileId, CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return [];

        IProcExecutor databaseProvider = procExecutorFactory(0);

        databaseProvider.SetProcedureParameters(ProcNames.HomeGetMenu, profileId);

        List<MenuDto> data = await databaseProvider.GetItems<MenuDto>(cancellationToken);

        return data;
    }

    public async Task<List<PermissionDto>> GetPermissions(int profileId, CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return [];

        IProcExecutor databaseProvider = procExecutorFactory(0);

        databaseProvider.SetProcedureParameters(ProcNames.HomeGetPermissions, profileId);

        List<PermissionDto> data = await databaseProvider.GetItems<PermissionDto>(cancellationToken);

        return data;
    }
}
