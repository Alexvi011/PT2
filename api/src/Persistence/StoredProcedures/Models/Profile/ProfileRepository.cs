// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Profile;
using Domain.Shared.Filters;
using Domain.Shared.Views;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Profile;

internal sealed class ProfileRepository(Func<int, IProcExecutor> procExecutorFactory) : IProfileRepository
{
    public int UserActionId { get; set; }

    public async Task<ViGrid<ViProfile>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileGetRecords, queryFilter, true);

        return await databaseProvider.GetPaginatedItems<ViProfile>(cancellationToken);
    }

    public async Task<ViProfileDetail?> GetRecordById(int profileId, CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileGetRecord, profileId);

        return await databaseProvider.GetItem<ViProfileDetail>(cancellationToken);
    }

    public async Task<int> CreateRecord(string name, string description, string accessJson, CancellationToken cancellationToken)
    {
        if (!IsDataFormCorrect(name, accessJson))
            return 0;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileCreateRecord, name, description, accessJson);

        return await databaseProvider.CreateItem(cancellationToken);
    }

    public async Task<bool> UpdateRecord(int profileId, string name, string description, string accessJson,
        CancellationToken cancellationToken)
    {
        if (profileId <= 0 || !IsDataFormCorrect(name, accessJson))
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileUpdateRecord, profileId, name, description, accessJson);

        return await databaseProvider.UpdateItem(cancellationToken);
    }

    public async Task<bool> DeleteRecord(int profileId, CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return false;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileDeleteRecord, profileId);

        return await databaseProvider.DeleteItem(cancellationToken);
    }

    public async Task<List<ViDropdown>> GetDropdownList(CancellationToken cancellationToken)
    {
        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileDropdown);

        return await databaseProvider.GetItems<ViDropdown>(cancellationToken);
    }

    public async Task<bool> IsRecordInUse(int profileId, CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return true;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileIsInUse, profileId);

        return await databaseProvider.ValidateData(cancellationToken);
    }

    public async Task<bool> IsNameInUse(int profileId, string name, CancellationToken cancellationToken)
    {
        if (profileId < 0 || string.IsNullOrWhiteSpace(name))
            return true;

        IProcExecutor databaseProvider = procExecutorFactory(UserActionId);

        databaseProvider.SetProcedureParameters(ProcNames.ProfileIsNameInUse, profileId, name);

        return await databaseProvider.ValidateData(cancellationToken);
    }

    private static bool IsDataFormCorrect(string name, string accessJson)
    {
        return !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(accessJson) && !accessJson.Equals("[]");
    }
}
