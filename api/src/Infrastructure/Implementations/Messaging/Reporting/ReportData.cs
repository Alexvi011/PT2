// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Enums;

namespace Infrastructure.Implementations.Messaging.Reporting;

internal class ReportData<TData>
{
    public ReportFormatKey Format { get; set; }

    public DirectoryKey Directory { get; init; }

    public string Name { get; set; } = string.Empty;

    public TData Data { get; set; } = default!;
}
