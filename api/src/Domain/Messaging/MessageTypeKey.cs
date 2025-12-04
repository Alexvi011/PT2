// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Messaging;

public enum MessageTypeKey : short
{
    [Description("Ninguno")]
    None = 0,

    [Description("Cargar multimedia")]
    UploadMultimedia = 1,

    [Description("Envíar correo electrónico")]
    EmailNotification = 2,

    [Description("Generar y envíar un report")]
    Reporting = 3,
}
