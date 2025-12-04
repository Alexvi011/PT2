// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Persistence.Context;

public sealed class DbContextSetup
{
    [Required]
    public string ConnectionString { get; init; } = string.Empty;

    public int CommandTimeout { get; init; }
}
