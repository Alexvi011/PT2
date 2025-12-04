// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Shared.Enums;

public enum UploadFileKey
{
    [Description("Archivo cargado correctamente")]
    Correct = 1,

    [Description("Archivo desconocido")]
    Unknown = 2,

    [Description("Content-Type desconocido")]
    ContentTypeNotAllowed = 3,

    [Description("Extensión desconocida")]
    ExtensionNotAllowed = 4,

    [Description("No ha sido posible cargar el archivo")]
    Incorrect = 5,

    [Description("Ha ocurrido un error durante la carga del archivo")]
    Error = 6,
}
