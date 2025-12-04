// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Session;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Implementations.Auth;

internal sealed class Authentication : IAuthentication
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public bool IsAuthenticated => IsUserAuthenticated();

    public ViSession Session => GetUserSession();

    public int UserId { get; }

    public int ProfileId { get; }

    public Authentication(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;

        if (!IsAuthenticated)
            return;

        UserId = Session.UserId;

        ProfileId = Session.ProfileId;
    }

    private bool IsUserAuthenticated() => _httpContextAccessor
        .HttpContext?
        .User
        .Identity?
        .IsAuthenticated ?? false;

    private ViSession GetUserSession()
    {
        Dictionary<object, object?> claims = _httpContextAccessor
            .HttpContext?
            .User
            .Claims.ToDictionary(
                object (x) => x.Type,
                object? (y) => y.Value) ?? throw new InvalidOperationException("User context is unavailable");

        return new ViSession(claims);
    }
}
