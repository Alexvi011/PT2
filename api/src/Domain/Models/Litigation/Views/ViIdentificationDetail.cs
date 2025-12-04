// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Litigation.Views;

public class ViIdentificationDetail : ViShared
{
    public short PersonTypeId { get; set; }

    public string PersonType { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Paternal { get; set; } = string.Empty;

    public string Maternal { get; set; } = string.Empty;

    public short RequestingAreaId { get; set; }

    public string RequestingArea { get; set; } = string.Empty;

    public string Number { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal MaxAmount { get; set; }

    public short RiskId { get; set; }

    public string Risk { get; set; } = string.Empty;

    public DateTime ValidFrom { get; set; }

    public DateTime ValidTo { get; set; }

    public string Purpose { get; set; } = string.Empty;

    public bool HasAgreement { get; set; }

    public string Agreement { get; set; } = string.Empty;

    public string Authority { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public short ContractTypeId { get; set; }

    public string ContractType { get; set; } = string.Empty;

    public short InterventionTypeId { get; set; }

    public string InterventionType { get; set; } = string.Empty;

    public int TaxEntityId { get; set; }

    public string TaxEntity { get; set; } = string.Empty;

    public int ResponsibleId { get; set; }

    public string Responsible { get; set; } = string.Empty;
}
