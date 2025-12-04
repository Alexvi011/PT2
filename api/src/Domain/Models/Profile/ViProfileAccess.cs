// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Access;
using Domain.Shared.Enums;

namespace Domain.Models.Profile;

public class ViProfileAccess(AccessDto access)
{
    public FunctionKey Id { get; } = access.FunctionId;

    public string Name { get; } = access.FunctionName;

    public bool IsAllowed { get; } = access.IsFunctionAllowed;

    public bool IsEnabled { get; } = access.IsFunctionEnabled;
}
