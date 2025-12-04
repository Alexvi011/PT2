// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Response;

public enum ApiErrorKey : short
{
    [Description("Ninguno")]
    None = 0,

    [Description("Autenticación")]
    Authentication = 1,

    [Description("Autortización")]
    Authorization = 2,

    [Description("Disponibilidad")]
    Availability = 3,

    [Description("Validación")]
    Validation = 4,

    [Description("Información inexistente")]
    Absence = 5,

    [Description("Información repetida")]
    Duplication = 6,

    [Description("Falla general")]
    Failure = 7,
}
