// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Response;

namespace Domain.Models.Home;

public static class HomeMessages
{
    public const string Model = "Home";

    #region success messages

    public static ApiSuccess GetMenuSuccess => ApiSuccess.Read(
        $"{Model}.{nameof(GetMenuSuccess)}",
        "El menú se ha obtenido correctamente.");

    public static ApiSuccess GetAccessSuccess => ApiSuccess.Read(
        $"{Model}.{nameof(GetAccessSuccess)}",
        "Los accesos se han obtenido correctamente.");

    #endregion

    #region error messages

    public static ApiError MenuNotFound => ApiError.Absence(
        $"{Model}.{nameof(MenuNotFound)}",
        "No ha sido posible obtener el menú.");

    public static ApiError AccessNotFound => ApiError.Absence(
        $"{Model}.{nameof(AccessNotFound)}",
        "No ha sido posible obtener los accesos.");

    #endregion
}
