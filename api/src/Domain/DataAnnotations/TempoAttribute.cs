// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed partial class TempoAttribute : ValidationAttribute
{
    [GeneratedRegex("([01]?[0-9]|2[0-3]):[0-5][0-9]")]
    private static partial Regex Expression();

    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        string? strValue = value.ToString();

        if (string.IsNullOrWhiteSpace(strValue))
            return true;

        return strValue.Length == 5 && Expression().IsMatch(strValue);
    }
}
