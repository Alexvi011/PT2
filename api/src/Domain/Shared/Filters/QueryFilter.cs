// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Shared.Filters;

public class QueryFilter : Filter
{
    public string? SortColumn { get; init; } = string.Empty;

    public SortDirectionKey SortDirection { get; init; } = SortDirectionKey.Default;

    public string Sorting => !string.IsNullOrWhiteSpace(SortColumn)
        ? $"{SortColumn}_{SortDirection}".ToLowerInvariant()
        : string.Empty;

}
