// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace EmailNotification.Configuration;

internal sealed class EmailNotificationJobSetup
{
    [Required]
    public string Key { get; init; } = string.Empty;

    [Required]
    public string Description { get; init; } = string.Empty;

    public string JobName => $"{Key}Job";

    public string JobData => $"{Key}Data";

    [Required]
    public string Name { get; init; } = string.Empty;

    [Required]
    public string Address { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;

    [Required]
    public string Host { get; init; } = string.Empty;

    public int Port { get; init; } = 0;

    public bool Ssl { get; init; } = false;
}
