// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Application.Abstractions.Auth;

public interface IAuthorization
{
    Task<bool> IsFeatureAllowed(int profileId, ScreenKey screen, FunctionKey function, CancellationToken cancellationToken);

    Task<bool> IsFeatureEnabled(string featureName, CancellationToken cancellationToken);
}
