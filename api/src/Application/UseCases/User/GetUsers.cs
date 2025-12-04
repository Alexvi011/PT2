// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.User;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Application.UseCases.User;

public sealed class GetUsersUseCase(string? sh, string? sc, SortDirectionKey sd, short pn, short ps) : IUseCase<ViGrid<ViUser>>
{
    public QueryFilter QueryFilter { get; } = new()
    {
        Search = sh,
        SortColumn = sc,
        SortDirection = sd,
        PageNumber = pn,
        PageSize = ps
    };
}

internal sealed class GetUsersHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IUserRepository> userFactory)
    : IHandler<GetUsersUseCase, ViGrid<ViUser>>
{
    public async Task<ApiResponse<ViGrid<ViUser>>> Handle(GetUsersUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Users,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViGrid<ViUser>>(GlobalModelMessages.FeatureNotAllowed(UserMessages.Model));

        IUserRepository userRepository = userFactory(authentication.UserId);

        ViGrid<ViUser> data = await userRepository.GetRecords(useCase.QueryFilter, cancellationToken);

        return ApiResponse.Success(data, UserMessages.ReadSuccess);
    }
}
