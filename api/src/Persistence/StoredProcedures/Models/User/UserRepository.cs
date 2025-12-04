// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.User;
using Domain.Shared.Filters;
using Domain.Shared.Views;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.User;

internal sealed class UserRepository(Func<int, IProcExecutor> procExecutorFactory) : IUserRepository
{
    public int UserActionId { get; set; }

    public async Task<ViGrid<ViUser>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserGetRecords, queryFilter, true);

        return await databaseProvider.GetPaginatedItems<ViUser>(cancellationToken);
    }

    public async Task<ViUserDetail?> GetRecordById(int userId, CancellationToken cancellationToken)
    {
        if (userId <= 0)
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserGetRecord, userId);

        return await databaseProvider.GetItem<ViUserDetail>(cancellationToken);
    }

    public async Task<int> CreateRecord(int number, short dependencyId, string name, string paternal, string maternal, string username, int profileId, CancellationToken cancellationToken)
    {
        if (dependencyId <= 0 || profileId <= 0 || string.IsNullOrWhiteSpace(username))
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserCreateRecord, number, dependencyId, name, paternal, maternal, username, profileId);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<bool> UpdateRecord(int userId, int profileId, CancellationToken cancellationToken)
    {
        if (userId <= 0 || profileId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserUpdateRecord, userId, profileId);

        return await databaseProvider.UpdateItem(cancellationToken);
    }

    public async Task<bool> DeleteRecord(int userId, CancellationToken cancellationToken)
    {
        if (userId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserDeleteRecord, userId);

        return await databaseProvider.DeleteItem(cancellationToken);
    }

    public async Task<List<ViDropdown>> GetDropdownList(CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserDropdown);

        return await databaseProvider.GetItems<ViDropdown>(cancellationToken);
    }

    public async Task<bool> IsUsernameInUse(string username, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
            return true;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.UserIsUsernameInUse, username);

        return await databaseProvider.ValidateData(cancellationToken);
    }
}
