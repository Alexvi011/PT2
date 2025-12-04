// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Access;

namespace Domain.Models.Profile;

public class ViProfileModule
{
    public string Name { get; set; } = string.Empty;

    public List<ViProfileScreen> Screens { get; private set; } = [];

    public void BuildScreens(List<AccessDto> access)
    {
        Screens = [];

        if (access.Count.Equals(0))
            return;

        foreach (var item in access.Select(x => new { Id = x.ScreenId, Name = x.ScreenName }).Distinct())
        {
            List<AccessDto> filteredAccess = access.FindAll(x => x.ScreenId.Equals(item.Id));

            ViProfileScreen screen = new()
            {
                Id = item.Id,
                Name = item.Name
            };

            screen.BuildAccess(filteredAccess);

            Screens.Add(screen);
        }

    }
}
