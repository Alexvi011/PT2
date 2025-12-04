// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Home;

namespace Application.UseCases.Home;

public sealed class GetPermissionsUseCase : IUseCase<List<ViPermission>>;

internal sealed class GetPermissionsHandler(
    IAuthentication authentication,
    IHomeRepository homeRepository)
    : IHandler<GetPermissionsUseCase, List<ViPermission>>
{
    public async Task<ApiResponse<List<ViPermission>>> Handle(GetPermissionsUseCase useCase, CancellationToken cancellationToken)
    {
        List<PermissionDto> items = await homeRepository.GetPermissions(authentication.ProfileId, cancellationToken);

        if (items.Count == 0)
            return ApiResponse.Failure<List<ViPermission>>(HomeMessages.AccessNotFound);

        List<ViPermission> permissions = [];

        var screens = items
            .Select(item => new { item.Id, item.Name })
            .Distinct();

        foreach (var screen in screens)
        {
            IEnumerable<FunctionKey> submenu = items
                .Where(item => item.Id == screen.Id)
                .Select(item => item.Function);

            permissions.Add(new ViPermission
            {
                Id = screen.Id,
                Name = screen.Name,
                Functions = submenu.ToList()
            });
        }

        return ApiResponse.Success(permissions, HomeMessages.GetAccessSuccess);
    }
}
