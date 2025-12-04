// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.User;
using Domain.Shared.Views;

namespace Application.UseCases.User;

public sealed class DropdownUsersUseCase : IUseCase<List<ViDropdown>>;

internal sealed class DropdownUsersHandler(
    Func<int, IUserRepository> userFactory)
    : IHandler<DropdownUsersUseCase, List<ViDropdown>>
{
    public async Task<ApiResponse<List<ViDropdown>>> Handle(DropdownUsersUseCase useCase,
        CancellationToken cancellationToken)
    {
        IUserRepository userRepository = userFactory(0);

        List<ViDropdown> data = await userRepository.GetDropdownList(cancellationToken);

        return ApiResponse.Success(data, UserMessages.ReadSuccess);
    }
}
