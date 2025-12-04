// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Instrument.Views;

public class ViInstrument : ViShared
{
    public string Fullname { get; set; } = string.Empty;
    public string MoralPerson { get; set; } = string.Empty;
    public string SocialReason { get; set; } = string.Empty;
    public string RequestDate { get; set; } = string.Empty;
}
