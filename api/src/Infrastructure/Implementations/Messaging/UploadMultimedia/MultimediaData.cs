// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Enums;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Implementations.Messaging.UploadMultimedia;

internal class MultimediaData
{
    public DirectoryKey Directory { get; init; }

    public FileTypeKey FileType { get; init; }

    public IFormFile? File { get; init; }
}
