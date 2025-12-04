// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Litigation.Requests;

public sealed class IdentificationRequest
{
    public short PersonTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Paternal { get; set; } = string.Empty;

    public string Maternal { get; set; } = string.Empty;

    public short RequestingAreaId { get; set; }

    public string Number { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal MaxAmount { get; set; }

    public short RiskId { get; set; }

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public string Purpose { get; set; } = string.Empty;

    public bool HasAgreement { get; set; }

    public string Agreement { get; set; } = string.Empty;

    public string Authority { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public short ContractTypeId { get; set; }

    public short InterventionTypeId { get; set; }

    public int TaxEntityId { get; set; }

    public int ResponsibleId { get; set; }
}
