// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Infrastructure.Implementations.Messaging.EmailNotification;

internal class EmailData
{
    public string FileName { get; init; } = string.Empty;

    public string To { get; init; } = string.Empty;

    public string Subject { get; init; } = string.Empty;

    public List<string>? Attachments { get; init; }

    public object[] Params { get; init; } = [];
}
