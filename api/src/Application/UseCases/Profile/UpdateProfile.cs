// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json;
using Application.Abstractions.Auth;
using Domain.Models.Profile;

namespace Application.UseCases.Profile;

public sealed class UpdateProfileUseCase(int profileId, ProfileRequest request) : IUseCase<bool>
{
    public int ProfileId { get; } = profileId;

    public string Name { get; } = request.Name;

    public string Description { get; } = request.Description;

    public string AccessJson => ConvertAccessToJson(request.Access);

    private static string ConvertAccessToJson(List<ProfileAccessRequest> access)
    {
        return access.Count > 0
            ? JsonSerializer.Serialize(access)
            : "[]";
    }
}

internal sealed class UpdateProfileHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IProfileRepository> profileFactory)
    : IHandler<UpdateProfileUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(UpdateProfileUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Profiles,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(ProfileMessages.Model));

        IProfileRepository profileRepository = profileFactory(authentication.UserId);

        bool isNameInUse = await profileRepository.IsNameInUse(useCase.ProfileId, useCase.Name, cancellationToken);

        if (isNameInUse)
            return ApiResponse.Failure<bool>(ProfileMessages.NameNotUnique);

        bool updateResult = await profileRepository.UpdateRecord(useCase.ProfileId, useCase.Name, useCase.Description, useCase.AccessJson, cancellationToken);

        return updateResult
            ? ApiResponse.Success(true, ProfileMessages.UpdateSuccess)
            : ApiResponse.Failure<bool>(ProfileMessages.UpdateFail);
    }
}
