// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Access;
using Domain.Shared.Enums;
using Microsoft.FeatureManagement;

namespace Infrastructure.Implementations.Auth;

internal sealed class Authorization(
    Func<int, IAccessRepository> accessFactory,
    IFeatureManager featureManager)
    : IAuthorization
{
    public async Task<bool> IsFeatureAllowed(int profileId, ScreenKey screen, FunctionKey function,
        CancellationToken cancellationToken)
    {
        if (profileId <= 0)
            return false;

        IAccessRepository accessRepository = accessFactory(0);

        return
            await accessRepository.IsFeatureAllowed(profileId, (short)screen, (short)function, cancellationToken);
    }

    public async Task<bool> IsFeatureEnabled(string featureName, CancellationToken cancellationToken) => await featureManager.IsEnabledAsync(featureName, cancellationToken);
}
