// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Profile;

namespace Application.UseCases.Profile;

public sealed class DeleteProfileUseCase(int profileId) : IUseCase<bool>
{
    public int ProfileId { get; } = profileId;
}

internal sealed class DeleteProfileHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IProfileRepository> profileFactory)
    : IHandler<DeleteProfileUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(DeleteProfileUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Profiles,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(ProfileMessages.Model));

        IProfileRepository profileRepository = profileFactory(authentication.UserId);

        bool isRecordInUse = await profileRepository.IsRecordInUse(useCase.ProfileId, cancellationToken);

        if (isRecordInUse)
            return ApiResponse.Failure<bool>(ProfileMessages.RecordIsInUse);

        bool deleteResult = await profileRepository.DeleteRecord(useCase.ProfileId, cancellationToken);

        return deleteResult
            ? ApiResponse.Success(true, ProfileMessages.DeleteSuccess)
            : ApiResponse.Failure<bool>(ProfileMessages.DeleteFail);
    }
}
