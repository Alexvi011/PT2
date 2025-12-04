// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Domain.DataAnnotations;

namespace Infrastructure.Settings;

internal sealed class LdapSetup
{
    [Required]
    public string Host { get; init; } = string.Empty;

    [NumericRequired]
    public int Port { get; init; }

    [Required]
    public string Domain { get; init; } = string.Empty;

    [Required]
    public string User { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    [Required]
    public string SearchBase { get; init; } = string.Empty;

    [Required]
    public string MemberOf { get; init; } = string.Empty;

    public int Timeout { get; init; }
}
