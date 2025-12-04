// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Messaging;
using Domain.Messaging;
using Domain.Shared.Enums;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Implementations.Messaging.UploadMultimedia;

internal sealed class UploadMultimediaMessage(MessengerBus bus) : IUploadMultimediaMessage
{
    private async Task SendAsync(DirectoryKey directory, FileTypeKey type, IFormFile? file)
    {
        if (file is null)
            return;

        MultimediaData multimediaData = new()
        {
            Directory = directory,
            FileType = type,
            File = file
        };

        await bus.Publish(MessageTypeKey.Reporting, multimediaData);
    }
}
