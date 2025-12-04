// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Instrument.Views;
public class ViGeneralInformationDetail : ViShared
{
    public short InstrumentTypeId { get; set; }
    public string InstrumentType { get; set; } = string.Empty;
    public string InstrumentName { get; set; } = string.Empty;
    public DateTime DateSignature { get; set; }
    public DateTime InitialValidity { get; set; }
    public DateTime FinalValidity { get; set; }
    public bool EarlyTermination { get; set; }
    public DateTime EndDate { get; set; }
}
