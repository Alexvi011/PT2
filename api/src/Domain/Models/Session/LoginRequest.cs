// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Domain.Resources;

namespace Domain.Models.Session;

public sealed record LoginRequest
{
    [Required(ErrorMessage = RequiredErrors.UsernameRequired)]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = RequiredErrors.PasswordRequired)]
    public string Password { get; init; } = string.Empty;
}
