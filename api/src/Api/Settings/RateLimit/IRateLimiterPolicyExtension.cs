// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.AspNetCore.RateLimiting;

namespace Api.Settings.RateLimit;

internal interface IRateLimiterPolicyExtension
{
    void AddPolicy(RateLimiterOptions options);
}
