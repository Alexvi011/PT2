// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Session;

namespace Application.Abstractions.Auth;

public interface IAuthentication
{
    bool IsAuthenticated { get; }

    ViSession Session { get; }

    int UserId { get; }

    int ProfileId { get; }
}
