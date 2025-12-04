// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Response;

public sealed record ApiSuccess
{
    public readonly string Code;

    public readonly string Description;

    private ApiSuccess(string? code, string? description, string operation)
    {
        Code = string.IsNullOrWhiteSpace(code) ? "General.Success" : code;

        operation = string.IsNullOrWhiteSpace(operation) ? string.Empty : $"{operation} operación exitosa.";

        Description = string.IsNullOrWhiteSpace(description) ? operation : description;
    }

    public static ApiSuccess Read(string? code, string? description = "Los registros se han obtenido correctamente.") => new(code, description, nameof(Read));

    public static ApiSuccess Detail(string? code, string? description = "El registro se ha obtenido correctamente.") => new(code, description, nameof(Detail));

    public static ApiSuccess Create(string? code, string? description = "El registro se ha creado correctamente.") => new(code, description, nameof(Create));

    public static ApiSuccess Update(string? code, string? description = "El registro se ha actualizado correctamente.") => new(code, description, nameof(Update));

    public static ApiSuccess ToggleStatus(string? code, string? description = "El estatus del registro se ha cambiado correctamente.") => new(code, description, nameof(ToggleStatus));

    public static ApiSuccess Delete(string? code, string? description = "El registro se ha eliminado correctamente.") => new(code, description, nameof(Delete));

    public static ApiSuccess Export(string? code, string? description = "Los registros se han exportado correctamente.") => new(code, description, nameof(Export));

    public static ApiSuccess Custom(string code, string description) => new(code, description, string.Empty);
}
