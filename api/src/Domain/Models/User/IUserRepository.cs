// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Domain.Models.User;

public interface IUserRepository
{
    Task<ViGrid<ViUser>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken);

    Task<ViUserDetail?> GetRecordById(int userId, CancellationToken cancellationToken);

    Task<int> CreateRecord(int number, short dependencyId, string name, string paternal, string maternal, string username, int profileId, CancellationToken cancellationToken);

    Task<bool> UpdateRecord(int userId, int profileId, CancellationToken cancellationToken);

    Task<bool> DeleteRecord(int userId, CancellationToken cancellationToken);

    Task<List<ViDropdown>> GetDropdownList(CancellationToken cancellationToken);

    Task<bool> IsUsernameInUse(string username, CancellationToken cancellationToken);
}
