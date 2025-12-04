// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Litigation.Views;

public class ViLitigationDetail : ViShared
{
    public string Alias { get; set; } = string.Empty;

    public short ClasificationId { get; set; }

    public string Clasification { get; set; } = string.Empty;

    public short SubjectId { get; set; }

    public string Subject { get; set; } = string.Empty;

    public short AdministrationId { get; set; }

    public string Administration { get; set; } = string.Empty;

    public short StatusId { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; }
}
