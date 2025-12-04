// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace Api.Settings.RateLimit;

internal sealed class FixedByUserPolicy(IOptions<RateLimiterSetup> options) : IRateLimiterPolicyExtension
{
    private readonly RateLimiterSetup _setup = options.Value;

    public void AddPolicy(RateLimiterOptions options)
    {
        options.AddPolicy("Fixed_By_User", httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.User.Identity?.Name?.ToString(),
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = _setup.LimitByUser,
                    Window = TimeSpan.FromSeconds(_setup.PeriodByUser),
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                    QueueLimit = 0
                })
        );
    }
}
