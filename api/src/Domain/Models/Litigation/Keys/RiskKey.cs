// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Litigation.Keys;

public enum RiskKey : short
{
    [Description("No aplica")]
    None = 1,

    [Description("Alto")]
    High = 2,

    [Description("Medio")]
    Medium = 3,

    [Description("Bajo")]
    Low = 4,
}
