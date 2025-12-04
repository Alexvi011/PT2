// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Response;

namespace Domain.Models.Session;

public static class SessionMessages
{
    public const string Model = "Session";

    #region success messages

    public static ApiSuccess LogInSuccess => ApiSuccess.Custom(
        $"{Model}.{nameof(LogInSuccess)}",
        "El usuario se ha conectado correctamente.");

    #endregion

    #region error messages

    public static readonly ApiError InvalidCredentials = ApiError.Failure(
        $"{Model}.{nameof(InvalidCredentials)}",
        "El usuario y/o contraseña con incorrectos.");

    public static readonly ApiError Fail = ApiError.Failure(
        $"{Model}.{nameof(Fail)}",
        "Ha ocurrido un error al iniciar sesión. Por favor, intenta más tarde nuevamente.");

    #endregion
}
