// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;

namespace Domain.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed class LongitudeAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null)
            return false;

        string? strValue = value.ToString();

        if (string.IsNullOrWhiteSpace(strValue))
            return false;

        if (!double.TryParse(strValue, out double longitude))
            return false;

        return longitude is >= -180 and <= 180;
    }
}
