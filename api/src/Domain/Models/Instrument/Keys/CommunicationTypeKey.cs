// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Instrument.Keys;

public enum CommunicationTypeKey : short
{
    [Description("No aplica")]
    None = 1,

    [Description("Oficio")]
    Officer = 2,

    [Description("Correo electrónico")]
    Mail = 3,

    [Description("Otro")]
    Another = 4,
}

