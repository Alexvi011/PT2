// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Access;
using Domain.Shared.Enums;

namespace Domain.Models.Profile;

public class ViProfileScreen
{
    public ScreenKey Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<ViProfileAccess> Access { get; private set; } = [];

    public void BuildAccess(List<AccessDto> access)
    {
        Access = [];

        if (access.Count.Equals(0))
            return;

        foreach (AccessDto item in access)
        {
            Access.Add(new ViProfileAccess(item));
        }

    }
}
