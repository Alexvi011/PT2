// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Access;
using Domain.Shared.Views;

namespace Domain.Models.Profile;

public class ViProfileDetail : ViShared
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public List<ViProfileModule> Modules { get; private set; } = [];

    public void BuildAccess(List<AccessDto> access)
    {
        Modules = [];

        if (access.Count.Equals(0))
            return;

        foreach (string moduleName in access.Select(x => x.ModuleName).Distinct())
        {
            List<AccessDto> filteredAccess = access.FindAll(x => x.ModuleName.Equals(moduleName, StringComparison.InvariantCultureIgnoreCase));

            ViProfileModule module = new() { Name = moduleName };

            module.BuildScreens(filteredAccess);

            Modules.Add(module);
        }
    }
}
