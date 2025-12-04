// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Api.Settings.Health;

internal sealed class HostSetup
{
    [Required]
    public string Path { get; init; } = string.Empty;

    [Required]
    public string Url { get; init; } = string.Empty;

    [Required]
    public string WebAppUrl { get; init; } = string.Empty;

    [Required]
    public string WebApiPath { get; init; } = string.Empty;

    [Required]
    public string WebApiUrl { get; init; } = string.Empty;
}
