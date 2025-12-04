// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Profile;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Application.UseCases.Profile;

public sealed class GetProfilesUseCase(string? sh, string? sc, SortDirectionKey sd, short pn, short ps) : IUseCase<ViGrid<ViProfile>>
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

internal sealed class GetProfilesHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IProfileRepository> profileFactory)
    : IHandler<GetProfilesUseCase, ViGrid<ViProfile>>
{
    public async Task<ApiResponse<ViGrid<ViProfile>>> Handle(GetProfilesUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Profiles,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViGrid<ViProfile>>(GlobalModelMessages.FeatureNotAllowed(ProfileMessages.Model));

        IProfileRepository profileRepository = profileFactory(authentication.UserId);

        ViGrid<ViProfile> data = await profileRepository.GetRecords(useCase.QueryFilter, cancellationToken);

        return ApiResponse.Success(data, ProfileMessages.ReadSuccess);
    }
}
