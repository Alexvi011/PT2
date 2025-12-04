// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Access;
using Domain.Models.Profile;

namespace Application.UseCases.Profile;

public sealed class GetProfileByIdUseCase(int profileId) : IUseCase<ViProfileDetail>
{
    public int ProfileId { get; } = profileId;
}

internal sealed class GetProfileByIdHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IProfileRepository> profileFactory,
    Func<int, IAccessRepository> accessFactory)
    : IHandler<GetProfileByIdUseCase, ViProfileDetail>
{
    public async Task<ApiResponse<ViProfileDetail>> Handle(GetProfileByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Profiles,
            FunctionKey.Detail, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViProfileDetail>(GlobalModelMessages.FeatureNotAllowed(ProfileMessages.Model));

        IProfileRepository profileRepository = profileFactory(authentication.UserId);

        IAccessRepository accessRepository = accessFactory(authentication.UserId);

        ViProfileDetail? data;
        List<AccessDto> access;

        if (useCase.ProfileId <= 0)
        {
            data = new ViProfileDetail();

            access = await accessRepository.GetAccess(0, cancellationToken);

            data.BuildAccess(access);

            return ApiResponse.Success(data, ProfileMessages.DetailSuccess);
        }

        data = await profileRepository.GetRecordById(useCase.ProfileId, cancellationToken);

        if (data is null)
            return ApiResponse.Failure<ViProfileDetail>(ProfileMessages.NotFound(useCase.ProfileId));

        access = await accessRepository.GetAccess(useCase.ProfileId, cancellationToken);

        data.BuildAccess(access);

        return ApiResponse.Success(data, ProfileMessages.DetailSuccess);
    }
}
