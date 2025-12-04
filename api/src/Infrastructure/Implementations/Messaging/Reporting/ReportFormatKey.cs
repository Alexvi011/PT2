// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Infrastructure.Implementations.Messaging.Reporting;

internal enum ReportFormatKey
{
    [Description("Formato con extensión .xlsx")]
    Xlsx = 1,

    [Description("Formato con extensión .pdf")]
    Pdf = 2,
}
