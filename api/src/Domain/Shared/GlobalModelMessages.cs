// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Response;

namespace Domain.Shared;

public static class GlobalModelMessages
{
    public static ApiError FeatureNotAllowed(string model) => ApiError.Authorization(
        $"{model}.{nameof(FeatureNotAllowed)}");

    public static ApiError FeatureNotAvailable(string model) => ApiError.Availability(
        $"{model}.{nameof(FeatureNotAvailable)}");
}
