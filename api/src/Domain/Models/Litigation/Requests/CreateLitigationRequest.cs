// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using Domain.DataAnnotations;

namespace Domain.Models.Litigation.Requests;

public sealed record CreateLitigationRequest
{
    [Required]
    public string Alias { get; set; } = string.Empty;

    [NumericRequired]
    public short ClasificationId { get; set; }

    [NumericRequired]
    public short SubjectId { get; set; }

    public short AdministrationId { get; set; }
}
