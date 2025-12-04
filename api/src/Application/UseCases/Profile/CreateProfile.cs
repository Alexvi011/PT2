// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json;
using Application.Abstractions.Auth;
using Domain.Models.Profile;

namespace Application.UseCases.Profile;

public sealed class CreateProfileUseCase(ProfileRequest request) : IUseCase<int>
{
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

internal sealed class CreateProfileHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IProfileRepository> profileFactory)
    : IHandler<CreateProfileUseCase, int>
{
    public async Task<ApiResponse<int>> Handle(CreateProfileUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Profiles,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<int>(GlobalModelMessages.FeatureNotAllowed(ProfileMessages.Model));

        IProfileRepository profileRepository = profileFactory(authentication.UserId);

        bool isNameInUse = await profileRepository.IsNameInUse(0, useCase.Name, cancellationToken);

        if (isNameInUse)
            return ApiResponse.Failure<int>(ProfileMessages.NameNotUnique);

        int newId = await profileRepository.CreateRecord(useCase.Name, useCase.Description, useCase.AccessJson, cancellationToken);

        return newId > 0
            ? ApiResponse.Success(newId, ProfileMessages.CreateSuccess)
            : ApiResponse.Failure<int>(ProfileMessages.CreateFail);
    }
}
