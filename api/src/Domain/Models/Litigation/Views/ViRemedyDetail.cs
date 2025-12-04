// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Litigation.Views;

public class ViRemedyDetail
{
    public string Appeal { get; set; } = string.Empty;

    public string JudicialAuthority { get; set; } = string.Empty;

    public string Number { get; set; } = string.Empty;

    public string ProceduralStatus { get; set; } = string.Empty;

    public DateTime ResolutionDate { get; set; }
}
