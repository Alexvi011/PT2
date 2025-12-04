// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel;

namespace Domain.Models.Instrument.Keys;

public enum InstrumentTypeKey : short
{
    [Description("No aplica")]
    None = 1,

    [Description("Contrato")]
    Contract = 2,

    [Description("Convenio")]
    Agreement = 3,

    [Description("Acta")]
    Minutes = 4,

    [Description("Otro")]
    Another = 5,
}
