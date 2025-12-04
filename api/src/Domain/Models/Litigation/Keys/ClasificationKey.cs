// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Litigation.Keys;

public enum ClasificationKey : short
{
    [Description("No aplica")]
    None = 1,

    [Description("Pasivo contingente")]
    ContingentLiability = 2,

    [Description("Cuentas por cobrar")]
    AccountsReceivable = 3,
}
