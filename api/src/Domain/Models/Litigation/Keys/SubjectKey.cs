// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Litigation.Keys;

public enum SubjectKey : short
{
    [Description("No aplica")]
    None = 1,

    [Description("Laboral")]
    Labor = 2,

    [Description("Civil / Mercantil")]
    Civil = 3,

    [Description("Administrativo")]
    Administrative = 4,

    [Description("Amparo")]
    Relief = 5,

    [Description("Agrario")]
    Agrarian = 6,

    [Description("Penal")]
    Criminal = 7,
}
