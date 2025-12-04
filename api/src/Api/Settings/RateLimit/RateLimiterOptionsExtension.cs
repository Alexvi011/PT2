// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Api.Settings.RateLimit;

internal sealed class RateLimiterOptionsExtension(IEnumerable<IRateLimiterPolicyExtension> policies) : IConfigureOptions<RateLimiterOptions>
{
    public void Configure(RateLimiterOptions options)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        foreach (IRateLimiterPolicyExtension policy in policies)
            policy.AddPolicy(options);
    }
}
