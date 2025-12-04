// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Enums;

namespace Domain.Models.Home;

public class MenuDto
{
    public ModuleKey ModuleId { get; set; }

    public string ModuleName { get; set; } = string.Empty;

    public string ModuleIco { get; set; } = string.Empty;

    public ScreenKey ScreenId { get; set; }

    public string ScreenName { get; set; } = string.Empty;

    public string ScreenIco { get; set; } = string.Empty;

    public string ScreenPath { get; set; } = string.Empty;
}
