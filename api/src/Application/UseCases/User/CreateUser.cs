// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.User;

namespace Application.UseCases.User;

public sealed class CreateUserUseCase(CreateUserRequest request) : IUseCase<int>
{
    public int Number { get; } = request.Employee;

    public short DependencyId { get; } = request.DependencyId;

    public string Name { get; } = DeconstructFullname("name", request.Fullname);

    public string Paternal { get; } = DeconstructFullname("paternal", request.Fullname);

    public string Maternal { get; } = DeconstructFullname("maternal", request.Fullname);

    public string Username { get; } = request.Username;

    public int ProfileId { get; } = request.ProfileId;

    private static string DeconstructFullname(string part, string fullname)
    {
        string[] parts = fullname.Split(' ');

        int partIndex = GetPartIndex(part);

        switch (partIndex)
        {
            case 0:
                return parts[0];
            case 1:
                return parts[1];
            case 2:
                {
                    switch (parts.Length)
                    {
                        case 3:
                            return parts[2];
                        case > 3:
                            {
                                IEnumerable<string> names = parts.Skip(2).Take(2);

                                return string.Join(" ", names);
                            }
                        default:
                            return string.Empty;
                    }
                }

            default:
                return string.Empty;
        }
    }

    private static int GetPartIndex(string part)
    {
        return part switch
        {
            "paternal" => 0,
            "maternal" => 1,
            "name" => 2,
            _ => -1
        };
    }
}

internal sealed class CreateUserHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IUserRepository> userFactory)
    : IHandler<CreateUserUseCase, int>
{
    public async Task<ApiResponse<int>> Handle(CreateUserUseCase useCase, CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Users,
            FunctionKey.Create, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<int>(GlobalModelMessages.FeatureNotAllowed(UserMessages.Model));

        IUserRepository userRepository = userFactory(authentication.UserId);

        bool isUsernameInUse = await userRepository.IsUsernameInUse(useCase.Name, cancellationToken);

        if (isUsernameInUse)
            return ApiResponse.Failure<int>(UserMessages.UsernameNotUnique);

        int newId = await userRepository.CreateRecord(useCase.Number, useCase.DependencyId, useCase.Name,
            useCase.Paternal, useCase.Maternal, useCase.Username, useCase.ProfileId, cancellationToken);

        return newId > 0
            ? ApiResponse.Success(newId, UserMessages.CreateSuccess)
            : ApiResponse.Failure<int>(UserMessages.CreateFail);
    }
}
