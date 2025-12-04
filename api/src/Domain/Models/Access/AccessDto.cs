// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Enums;

namespace Domain.Models.Access;

public class AccessDto
{
    public string ModuleName { get; set; } = string.Empty;

    public ScreenKey ScreenId { get; set; }

    public string ScreenName { get; set; } = string.Empty;

    public FunctionKey FunctionId { get; set; }

    public string FunctionName { get; set; } = string.Empty;

    public bool IsFunctionAllowed { get; set; }

    public bool IsFunctionEnabled { get; set; }
}
