// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Session;

namespace Application.Abstractions.Providers;

public interface IJwtBearerProvider
{
    int ExpirationTime { get; set; }

    string GenerateToken(ViSession? session);

    string GenerateToken();
}
