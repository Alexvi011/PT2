// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Shared.DataTransferObjects;

public class PasswordStructureDto
{
    public short MinLength { get; set; } = 12;

    public short MaxLength { get; set; } = 32;

    public short MinLetters { get; set; } = 6;

    public bool ValUppercaseLetters { get; init; } = true;

    public short MinUppercaseLetters { get; set; } = 2;

    public bool ValDigits { get; init; } = true;

    public short MinDigits { get; set; } = 3;

    public bool ValSpecialCharacters { get; init; } = true;

    public short MinSpecialCharacters { get; set; } = 3;

    public string SpecialCharacters { get; init; } = ".:,;()[]{}¿?¡!$%&+-*/_<>";
}
