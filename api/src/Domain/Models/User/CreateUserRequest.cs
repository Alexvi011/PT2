// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

namespace Domain.Models.User;

public sealed record CreateUserRequest
{
    public int Employee { get; init; }

    public short DependencyId { get; init; }

    public string Fullname { get; init; } = string.Empty;

    public string Username { get; init; } = string.Empty;

    public int ProfileId { get; init; }
}
