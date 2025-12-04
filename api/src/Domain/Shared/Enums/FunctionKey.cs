// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Shared.Enums;

public enum FunctionKey : short
{
    [Description("Consulta")]
    Read = 01,

    [Description("Detalle")]
    Detail = 02,

    [Description("Crear")]
    Create = 03,

    [Description("Editar")]
    Update = 04,

    [Description("Eliminar")]
    Delete = 05,
}
