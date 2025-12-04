// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Domain.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed partial class EmailAttribute : ValidationAttribute
{
    [GeneratedRegex("^[a-z0-9._-]+@[a-z0-9.-]+\\.[a-z]{2,}$")]
    private static partial Regex Expression();

    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        string? strValue = value.ToString();

        return string.IsNullOrWhiteSpace(strValue) || Expression().IsMatch(strValue);
    }
}
