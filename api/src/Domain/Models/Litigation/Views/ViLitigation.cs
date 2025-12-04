// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Litigation.Views;

public class ViLitigation : ViShared
{
    public string Alias { get; set; } = string.Empty;

    public string Clasification { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; }
}
