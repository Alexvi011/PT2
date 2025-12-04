// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Response;

public sealed record ApiError
{
    public readonly string Code;

    public readonly string Description;

    public readonly ApiErrorKey Type;

    private ApiError(string code, string description, ApiErrorKey type)
    {
        Code = code;

        Description = description;

        Type = type;
    }

    public static readonly ApiError None = new(string.Empty, string.Empty, ApiErrorKey.None);

    public static readonly ApiError NullValue = new("General.Null", "Se proporcionó un valor nulo.", ApiErrorKey.Failure);

    public static ApiError Authentication(string code = "General.Unauthenticated", string description = "Missing or invalid token.") => new(code, description, ApiErrorKey.Authentication);

    public static ApiError Authorization(string code, string description = "You are not authorized to perform this action.") => new(code, description, ApiErrorKey.Authorization);

    public static ApiError Availability(string code, string description = "The feature is not available.") => new(code, description, ApiErrorKey.Availability);

    public static ApiError Validation(string code, string description) => new(code, description, ApiErrorKey.Validation);

    public static ApiError Absence(string code, string description) => new(code, description, ApiErrorKey.Absence);

    public static ApiError Duplication(string code, string description) => new(code, description, ApiErrorKey.Duplication);

    public static ApiError Failure(string code, string description) => new(code, description, ApiErrorKey.Failure);
}
