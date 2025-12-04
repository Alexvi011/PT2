// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.User;

namespace Application.UseCases.User;

public sealed class GetUserByIdUseCase(int userId) : IUseCase<ViUserDetail>
{
    public int UserId { get; } = userId;
}

internal sealed class GetUserByIdHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IUserRepository> userFactory)
    : IHandler<GetUserByIdUseCase, ViUserDetail>
{
    public async Task<ApiResponse<ViUserDetail>> Handle(GetUserByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Users,
            FunctionKey.Detail, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViUserDetail>(GlobalModelMessages.FeatureNotAllowed(UserMessages.Model));

        if (useCase.UserId <= 0)
            return ApiResponse.Failure<ViUserDetail>(UserMessages.NotFound(useCase.UserId));

        IUserRepository userRepository = userFactory(authentication.UserId);

        ViUserDetail? data = await userRepository.GetRecordById(useCase.UserId, cancellationToken);

        return data is not null
        ? ApiResponse.Success(data, UserMessages.DetailSuccess)
        : ApiResponse.Failure<ViUserDetail>(UserMessages.NotFound(useCase.UserId));
    }
}
