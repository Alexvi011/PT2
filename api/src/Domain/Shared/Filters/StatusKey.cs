// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Shared.Filters;

public enum StatusKey : short
{
    [Description("Todo")]
    Any = 0,

    [Description("Activo")]
    Active = 1,

    [Description("Inactivo")]
    Inactive = 2,

    [Description("Incompleto")]
    Incomplete = 3,

    [Description("Histórico")]
    Historical = 4,

    [Description("Eliminado")]
    Deleted = 5,
}
