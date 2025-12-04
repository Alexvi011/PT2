// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Litigation.Keys;

public enum AdministrationTypeKey : short
{
    [Description("No aplica")]
    None = 1,

    [Description("Contrataciones públicas")]
    PublicProcurement = 2,

    [Description("Procedimientos administrativos")]
    AdministrativeProcedures = 3,
}
