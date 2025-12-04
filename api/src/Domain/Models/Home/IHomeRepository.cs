// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Home;

public interface IHomeRepository
{
    Task<List<MenuDto>> GetMenu(int profileId, CancellationToken cancellationToken);

    Task<List<PermissionDto>> GetPermissions(int profileId, CancellationToken cancellationToken);
}
