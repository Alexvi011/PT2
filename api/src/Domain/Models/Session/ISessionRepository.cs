// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.Session;

public interface ISessionRepository
{
    Task<ViSession?> LogIn(string username, CancellationToken cancellationToken);
}
