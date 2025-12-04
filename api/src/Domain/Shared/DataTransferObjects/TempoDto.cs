// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Shared.DataTransferObjects;

public class TempoDto
{
    public int Hour { get; init; }

    public int Minute { get; init; }

    public int Second { get; init; }
}
