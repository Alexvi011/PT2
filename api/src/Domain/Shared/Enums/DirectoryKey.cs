// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Shared.Enums;

public enum DirectoryKey : short
{
    [Description("multimedia")]
    Root = 10,

    [Description("contrato")]
    Contract = 20,
}
