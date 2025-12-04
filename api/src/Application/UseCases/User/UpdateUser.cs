// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.User;

namespace Application.UseCases.User;

public sealed class UpdateUserUseCase(int userId, UpdateUserRequest request) : IUseCase<bool>
{
    public int UserId { get; } = userId;

    public int ProfileId { get; } = request.ProfileId;
}

internal sealed class UpdateUserHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IUserRepository> userFactory)
    : IHandler<UpdateUserUseCase, bool>
{
    public async Task<ApiResponse<bool>> Handle(UpdateUserUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Users,
            FunctionKey.Update, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<bool>(GlobalModelMessages.FeatureNotAllowed(UserMessages.Model));

        IUserRepository userRepository = userFactory(authentication.UserId);

        bool updateResult = await userRepository.UpdateRecord(useCase.UserId, useCase.ProfileId, cancellationToken);

        return updateResult
            ? ApiResponse.Success(true, UserMessages.UpdateSuccess)
            : ApiResponse.Failure<bool>(UserMessages.UpdateFail);
    }
}
