// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Shared.Filters;

public enum SortDirectionKey : short
{
    [Description("Predeterminado")]
    Default = 1,

    [Description("Ascedente")]
    Ascending = 2,

    [Description("Descedente")]
    Descending = 3,
}
