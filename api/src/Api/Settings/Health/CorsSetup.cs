// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.DataAnnotations;

namespace Api.Settings.Health;

internal sealed class CorsSetup
{
    [ListRequired]
    public string[] Origins { get; init; } = [];

    [ListRequired]
    public string[] Methods { get; init; } = [];

    [ListRequired]
    public string[] Headers { get; init; } = [];

    [ListRequired]
    public string[] ExposedHeaders { get; init; } = [];

    [NumericRequired]
    public long PreflightMaxAge { get; init; }
}
