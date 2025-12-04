// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Home;

namespace Application.UseCases.Home;

public sealed class GetMenuUseCase : IUseCase<List<ViMenu>>;

internal sealed class GetMenuHandler(
    IAuthentication authentication,
    IHomeRepository homeRepository)
    : IHandler<GetMenuUseCase, List<ViMenu>>
{
    public async Task<ApiResponse<List<ViMenu>>> Handle(GetMenuUseCase useCase, CancellationToken cancellationToken)
    {
        List<MenuDto> items = await homeRepository.GetMenu(authentication.ProfileId, cancellationToken);

        if (items.Count == 0)
            return ApiResponse.Failure<List<ViMenu>>(HomeMessages.MenuNotFound);

        List<ViMenu> menu = [];

        var modules = items
            .Select(item => new { item.ModuleId, item.ModuleName, item.ModuleIco })
            .Distinct();

        foreach (var module in modules)
        {
            IEnumerable<ViSubmenu> submenu = items
                .Where(item => item.ModuleId == module.ModuleId)
                .Select(item => new ViSubmenu
                {
                    Id = item.ScreenId,
                    Name = item.ScreenName,
                    Ico = item.ScreenIco,
                    Path = item.ScreenPath
                });

            menu.Add(new ViMenu
            {
                Id = module.ModuleId,
                Name = module.ModuleName,
                Ico = module.ModuleIco,
                Options = submenu.ToList()
            });
        }

        return ApiResponse.Success(menu, HomeMessages.GetMenuSuccess);
    }
}
