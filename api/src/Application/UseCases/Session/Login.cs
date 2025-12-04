// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Providers;
using Domain.Models.Session;

namespace Application.UseCases.Session;

public sealed class LoginUseCase(LoginRequest request) : IUseCase<ViSession>
{
    public string Username { get; } = request.Username;

    public string Password { get; } = request.Password;
}

internal sealed class LoginHandler(
    ISessionRepository sessionRepository,
    ILdapProvider ldapProvider)
    : IHandler<LoginUseCase, ViSession>
{
    public async Task<ApiResponse<ViSession>> Handle(LoginUseCase useCase, CancellationToken cancellationToken)
    {
        bool isUserAuthenticated = ldapProvider.IsUserAuthenticated(useCase.Username, useCase.Password);

        if (!isUserAuthenticated)
            return ApiResponse.Failure<ViSession>(SessionMessages.InvalidCredentials);

        ViSession? session = await sessionRepository.LogIn(useCase.Username, cancellationToken);

        return session is not null
            ? ApiResponse.Success(session, SessionMessages.LogInSuccess)
            : ApiResponse.Failure<ViSession>(SessionMessages.Fail);
    }
}
