// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Litigation.Views;

public class ViTotalLitigations
{
    public string Subject { get; set; } = string.Empty;

    public int SubtotalQuantity { get; set; }

    public decimal SubtotalAmount { get; set; }

    public int ContingentQuantity { get; set; }

    public decimal ContingentAmount { get; set; }

    public int AccountsQuantity { get; set; }

    public decimal AccountsAmount { get; set; }
}
