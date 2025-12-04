// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Domain.Models.Profile;

public interface IProfileRepository
{
    Task<ViGrid<ViProfile>> GetRecords(QueryFilter queryFilter, CancellationToken cancellationToken);

    Task<ViProfileDetail?> GetRecordById(int profileId, CancellationToken cancellationToken);

    Task<int> CreateRecord(string name, string description, string accessJson, CancellationToken cancellationToken);

    Task<bool> UpdateRecord(int profileId, string name, string description, string accessJson, CancellationToken cancellationToken);

    Task<bool> DeleteRecord(int profileId, CancellationToken cancellationToken);

    Task<List<ViDropdown>> GetDropdownList(CancellationToken cancellationToken);

    Task<bool> IsRecordInUse(int profileId, CancellationToken cancellationToken);

    Task<bool> IsNameInUse(int profileId, string name, CancellationToken cancellationToken);
}
