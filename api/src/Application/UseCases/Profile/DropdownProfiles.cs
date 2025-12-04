// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Profile;
using Domain.Shared.Views;

namespace Application.UseCases.Profile;

public sealed class DropdownProfilesUseCase : IUseCase<List<ViDropdown>>;

internal sealed class DropdownProfilesHandler(
    Func<int, IProfileRepository> profileFactory)
    : IHandler<DropdownProfilesUseCase, List<ViDropdown>>
{
    public async Task<ApiResponse<List<ViDropdown>>> Handle(DropdownProfilesUseCase useCase,
        CancellationToken cancellationToken)
    {
        IProfileRepository profileRepository = profileFactory(0);

        List<ViDropdown> data = await profileRepository.GetDropdownList(cancellationToken);

        return ApiResponse.Success(data, ProfileMessages.ReadSuccess);
    }
}
