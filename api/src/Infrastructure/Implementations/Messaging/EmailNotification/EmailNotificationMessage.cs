// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Messaging;
using Domain.Messaging;

namespace Infrastructure.Implementations.Messaging.EmailNotification;

internal sealed class EmailNotificationMessage(MessengerBus bus) : IEmailNotificationMessage
{
    private async Task SendAsync(string fileName, string to, string subject, List<string>? urlAttachmentFiles, params object[] data)
    {
        if (string.IsNullOrWhiteSpace(to) || string.IsNullOrWhiteSpace(subject))
            return;

        EmailData emailData = new()
        {
            FileName = fileName,
            To = to,
            Subject = subject,
            Attachments = urlAttachmentFiles,
            Params = data
        };

        await bus.Publish(MessageTypeKey.EmailNotification, emailData);
    }
}
