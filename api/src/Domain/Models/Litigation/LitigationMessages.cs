// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Response;

namespace Domain.Models.Litigation;

public static class LitigationMessages
{
    public const string Model = "Litigation";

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

    public static ApiSuccess CloseSuccess => ApiSuccess.Custom(
        $"{Model}.{nameof(CloseSuccess)}",
        "El expediente se ha cerrado correctamente.");

    public static ApiSuccess ConcludeSuccess => ApiSuccess.Custom(
        $"{Model}.{nameof(ConcludeSuccess)}",
        "El expediente se ha concluido correctamente.");

    public static ApiSuccess CreateIdentificationSuccess => ApiSuccess.Create(
        $"{Model}.{nameof(CreateIdentificationSuccess)}");

    public static ApiSuccess UpdateIdentificationSuccess => ApiSuccess.Update(
        $"{Model}.{nameof(UpdateIdentificationSuccess)}");

    public static ApiSuccess CreateRemedySuccess => ApiSuccess.Create(
        $"{Model}.{nameof(CreateRemedySuccess)}");

    #endregion

    #region ApiError messages

    public static ApiError NotFound(int litigationId) => ApiError.Absence(
        $"{Model}.{nameof(NotFound)}",
        $"El expediente con el Id = '{litigationId}' no ha sido encontrado.");
    
    public static readonly ApiError CreateFail = ApiError.Failure(
        $"{Model}.{nameof(CreateFail)}",
        "La creación del registro ha fallado.");

    public static readonly ApiError UpdateFail = ApiError.Failure(
        $"{Model}.{nameof(UpdateFail)}",
        "La actualización del registro ha fallado.");

    public static readonly ApiError DeleteFail = ApiError.Failure(
        $"{Model}.{nameof(DeleteFail)}",
        "La eliminación del registro ha fallado.");

    public static readonly ApiError CloseFail = ApiError.Failure(
        $"{Model}.{nameof(CloseFail)}",
        "El cerrado del expediente ha fallado.");

    public static readonly ApiError ConcludeFail = ApiError.Failure(
        $"{Model}.{nameof(ConcludeFail)}",
        "La conclusión del expediente ha fallado.");

    public static readonly ApiError CreateIdentificationFail = ApiError.Failure(
        $"{Model}.{nameof(CreateIdentificationFail)}",
        "La creación de la identificación ha fallado.");

    public static readonly ApiError UpdateIdentificationFail = ApiError.Failure(
        $"{Model}.{nameof(UpdateIdentificationFail)}",
        "La actualización del registro ha fallado.");

    public static readonly ApiError CreateRemedyFail = ApiError.Failure(
        $"{Model}.{nameof(CreateRemedyFail)}",
        "La creación del medio de impugnación ha fallado.");

    #endregion
}
