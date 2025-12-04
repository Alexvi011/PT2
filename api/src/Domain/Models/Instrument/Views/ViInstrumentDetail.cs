// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Instrument.Views;

public class ViInstrumentDetail : ViShared
{
    public string Name { get; set; } = string.Empty;
    public string PaternalSurname { get; set; } = string.Empty;
    public string MaternalSurname { get; set; } = string.Empty;
    public bool MoralityPerson { get; set; }
    public string SocialReason { get; set; } = string.Empty;
    public string RequestDate { get; set; } = string.Empty;
    public short CommunicationTypeId { get; set; }
    public string CommunicationType { get; set; } = string.Empty;
}
