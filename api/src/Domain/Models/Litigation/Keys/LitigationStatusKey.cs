// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Litigation.Keys;

public enum LitigationStatusKey : short
{
    [Description("Activo")]
    Active = 1,

    [Description("Concluido")]
    Concluded = 2,

    [Description("Cancelado")]
    Cancelled = 3,
}
