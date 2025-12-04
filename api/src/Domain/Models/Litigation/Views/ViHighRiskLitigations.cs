// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Litigation.Views;

public class ViHighRiskLitigations
{
    public string Subject { get; set; } = string.Empty;

    public int SubtotalQuantity { get; set; }

    public decimal SubtotalAmount { get; set; }

    public int HighRiskQuantity { get; set; }

    public decimal HighRiskAmount { get; set; }

    public decimal HighRiskPercentage { get; set; }
}
