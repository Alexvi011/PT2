// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed partial class NumericRequiredAttribute : ValidationAttribute
{
    [GeneratedRegex("[^.0-9]")]
    private static partial Regex Expression();

    public override bool IsValid(object? value)
    {
        if (value == null)
            return false;

        string? strValue = value.ToString();

        if (string.IsNullOrWhiteSpace(strValue))
            return false;

        if (Expression().IsMatch(strValue))
            return false;

        switch (value.GetType().Name)
        {
            case nameof(Decimal):
                return decimal.Parse(strValue) > 0;
            case nameof(Double):
                return double.Parse(strValue) > 0;
            case "Long":
            case nameof(Int64):
                return long.Parse(strValue) > 0;
            case "Int":
            case nameof(Int32):
                return int.Parse(strValue) > 0;
            case "Short":
            case nameof(Int16):
                return short.Parse(strValue) > 0;
            default:
                if (!double.TryParse(strValue, out double doubleNum))
                    return false;

                return doubleNum > 0;
        }
    }
}
