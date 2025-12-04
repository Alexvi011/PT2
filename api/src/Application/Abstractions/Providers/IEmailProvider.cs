// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Application.Abstractions.Providers;

public interface IEmailProvider
{
    void Send(string to, string subject, string body, List<string>? attachments);
}
