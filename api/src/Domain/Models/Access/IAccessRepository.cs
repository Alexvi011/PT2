// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Access;

public interface IAccessRepository
{
    Task<List<AccessDto>> GetAccess(int profileId, CancellationToken cancellationToken);

    Task<bool> IsFeatureAllowed(int profileId, short screenId, short functionId, CancellationToken cancellationToken);
}
