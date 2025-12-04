// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Shared.Filters;

public class Filter
{
    public string? Search { get; init; } = string.Empty;

    public short PageNumber { get; init; } = 1;

    public short PageSize { get; init; } = 10;
}
