// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Infrastructure.Settings;

internal sealed class JwtBearerSetup
{
    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Required]
    public string SecretKey { get; init; } = string.Empty;

    public byte[] SecretKeyEncoded => Encoding.UTF8.GetBytes(SecretKey);
}
