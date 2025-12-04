// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Api.Settings.Docs;

public sealed class SwaggerSetup
{
    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string ProjectName { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;
}
