// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Response;

namespace Domain.Models.Profile;

public static class ProfileMessages
{
    public const string Model = "Profile";

    #region ApiSuccess messages

    public static ApiSuccess ReadSuccess => ApiSuccess.Read(
        $"{Model}.{nameof(ReadSuccess)}");

    public static ApiSuccess DetailSuccess => ApiSuccess.Detail(
        $"{Model}.{nameof(DetailSuccess)}");

    public static ApiSuccess CreateSuccess => ApiSuccess.Create(
        $"{Model}.{nameof(CreateSuccess)}");

    public static ApiSuccess UpdateSuccess => ApiSuccess.Update(
        $"{Model}.{nameof(UpdateSuccess)}");

    public static ApiSuccess DeleteSuccess => ApiSuccess.Delete(
        $"{Model}.{nameof(DeleteSuccess)}");

    public static ApiSuccess DropdownSuccess => ApiSuccess.Custom(
        $"{Model}.{nameof(DropdownSuccess)}",
        "Las opciones del menú desplegable se han cargado correctamente.");

    #endregion

    #region ApiError messages

    public static ApiError NotFound(long profileId) => ApiError.Absence(
        $"{Model}.{nameof(NotFound)}",
        $"El perfil con el Id = '{profileId}' no ha sido encontrado.");

    public static readonly ApiError CreateFail = ApiError.Failure(
        $"{Model}.{nameof(CreateFail)}",
        "La creación del registro ha fallado.");

    public static readonly ApiError UpdateFail = ApiError.Failure(
        $"{Model}.{nameof(UpdateFail)}",
        "La actualización del registro ha fallado.");

    public static readonly ApiError DeleteFail = ApiError.Failure(
        $"{Model}.{nameof(DeleteFail)}",
        "La eliminación del registro ha fallado.");

    public static readonly ApiError NameNotUnique = ApiError.Duplication(
        $"{Model}.{nameof(NameNotUnique)}",
        "El nombre ingresado ya está registrado. Use un valor diferente e intente nuevamente.");

    public static readonly ApiError RecordIsInUse = ApiError.Validation(
        $"{Model}.{nameof(RecordIsInUse)}",
        "No es posible realizar esta acción porque el perfil está actualmente en uso.");

    #endregion
}
