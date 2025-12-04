// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Views;

namespace Domain.Models.Profile;

public class ViProfile : ViShared
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
