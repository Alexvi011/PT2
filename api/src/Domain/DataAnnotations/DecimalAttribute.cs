// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed partial class DecimalAttribute : ValidationAttribute
{
    [GeneratedRegex("[^-.0-9]")]
    private static partial Regex Expression();

    [GeneratedRegex("\\.")]
    private static partial Regex ExpressionDot();

    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        string? strValue = value.ToString();

        if (string.IsNullOrWhiteSpace(strValue))
            return true;

        if (Expression().IsMatch(strValue))
            return false;

        int coincidences = ExpressionDot().Matches(strValue).Count;

        return coincidences <= 1;
    }
}
