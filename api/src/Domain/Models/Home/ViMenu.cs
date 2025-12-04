// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Enums;

namespace Domain.Models.Home;

public class ViMenu
{
    public ModuleKey Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Ico { get; set; } = string.Empty;

    public List<ViSubmenu> Options { get; set; } = [];
}
