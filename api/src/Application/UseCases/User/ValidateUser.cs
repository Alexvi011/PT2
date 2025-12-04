// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Application.Abstractions.Providers;
using Domain.Models.User;

namespace Application.UseCases.User;

public sealed class ValidateUserUseCase(int employeeId) : IUseCase<ViUserDetail>
{
    public int EmployeeNumber { get; } = employeeId;
}

internal sealed class ValidateUserHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    ILdapProvider ldapProvider)
    : IHandler<ValidateUserUseCase, ViUserDetail>
{
    public async Task<ApiResponse<ViUserDetail>> Handle(ValidateUserUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Users,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViUserDetail>(GlobalModelMessages.FeatureNotAllowed(UserMessages.Model));

        if (useCase.EmployeeNumber <= 0)
            return ApiResponse.Failure<ViUserDetail>(UserMessages.EmployeeNotFound(useCase.EmployeeNumber));

        ViUserDetail? data = ldapProvider.GetUserInfo(useCase.EmployeeNumber);

        return data is not null
            ? ApiResponse.Success(data, UserMessages.DetailSuccess)
            : ApiResponse.Failure<ViUserDetail>(UserMessages.EmployeeNotFound(useCase.EmployeeNumber));
    }
}
