// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Response;

namespace Domain.Models.Instrument;

public static class InstrumentMessages
{
    public const string Model = "Instrument";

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

    public static ApiSuccess CreateGeneralnformationSuccess => ApiSuccess.Create(
    $"{Model}.{nameof(CreateGeneralnformationSuccess)}");
    #endregion

    #region ApiError messages

    public static ApiError NotFound(long profileId) => ApiError.Absence(
        $"{Model}.{nameof(NotFound)}",
        $"El instrumento jurídico con el Id = '{profileId}' no ha sido encontrado.");

    public static readonly ApiError CreateFail = ApiError.Failure(
        $"{Model}.{nameof(CreateFail)}",
        "La creación del registro ha fallado.");

    public static readonly ApiError UpdateFail = ApiError.Failure(
        $"{Model}.{nameof(UpdateFail)}",
        "La actualización del registro ha fallado.");

    public static readonly ApiError DeleteFail = ApiError.Failure(
        $"{Model}.{nameof(DeleteFail)}",
        "La eliminación del registro ha fallado.");

    public static readonly ApiError CreateGeneralInformationFail = ApiError.Failure(
    $"{Model}.{nameof(CreateGeneralInformationFail)}",
    "La creación de la información general ha fallado.");
    #endregion
}
