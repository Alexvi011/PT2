// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Domain.DataAnnotations;

namespace Api.Settings.RateLimit;

internal sealed class RateLimiterSetup
{
    [Required]
    public string PartitionIpKey { get; init; } = string.Empty;

    [NumericRequired]
    public int LimitByIp { get; init; }

    [NumericRequired]
    public long PeriodByIp { get; init; }

    [NumericRequired]
    public int LimitByUser { get; init; }

    [NumericRequired]
    public long PeriodByUser { get; init; }
}
