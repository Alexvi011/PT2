// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Profile;

public sealed record ProfileAccessRequest
{
    public short ScreenId { get; set; }

    public short FunctionId { get; set; }
}
