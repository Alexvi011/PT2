// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Domain.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed class AmountAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        string? strValue = value.ToString();

        if (string.IsNullOrWhiteSpace(strValue))
            return true;

        if (!decimal.TryParse(strValue, out decimal amount))
            return false;

        if (amount < 0)
            return false;

        int dotIndex = strValue.IndexOf('.');

        if (dotIndex == -1)
            return true;

        string decimals = strValue[(dotIndex + 1)..];

        return decimals.Length <= 2;
    }
}
