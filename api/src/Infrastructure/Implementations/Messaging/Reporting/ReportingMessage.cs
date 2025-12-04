// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Messaging;
using Domain.Messaging;
using Domain.Shared.Enums;

namespace Infrastructure.Implementations.Messaging.Reporting;

internal sealed class ReportingMessage(MessengerBus bus) : IReportingMessage
{
    private async Task SendAsync<TData>(ReportFormatKey format, DirectoryKey directory, string name, TData data)
    {
        if (string.IsNullOrWhiteSpace(name))
            return;

        ReportData<TData> reportData = new()
        {
            Format = format,
            Directory = directory,
            Name = name,
            Data = data
        };

        await bus.Publish(MessageTypeKey.Reporting, reportData);
    }
}
