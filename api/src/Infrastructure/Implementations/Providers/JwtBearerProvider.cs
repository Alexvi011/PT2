// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Security.Claims;
using Application.Abstractions.Auth;
using Application.Abstractions.Providers;
using Domain.Models.Session;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Implementations.Providers;

internal sealed class JwtBearerProvider(
    IOptions<JwtBearerSetup> options,
    IAuthentication authentication)
    : IJwtBearerProvider
{
    private readonly JwtBearerSetup _options = options.Value;

    private readonly JsonWebTokenHandler _tokenHandler = new();

    public int ExpirationTime { get; set; } = 540;

    public string GenerateToken(ViSession? session)
    {
        SecurityTokenDescriptor? token = SetJwtSecurityToken(session);

        return token is null ? string.Empty : _tokenHandler.CreateToken(token);
    }

    public string GenerateToken()
    {
        if (!authentication.IsAuthenticated)
            return string.Empty;

        SecurityTokenDescriptor? token = SetJwtSecurityToken(authentication.Session);

        return token is null ? string.Empty : _tokenHandler.CreateToken(token);
    }

    private SecurityTokenDescriptor? SetJwtSecurityToken(ViSession? session)
    {
        if (session is null)
            return null;

        SymmetricSecurityKey symmetricSecurityKey = new(_options.SecretKeyEncoded);

        SigningCredentials signingCredentials = new(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        ClaimsIdentity claimsIdentity = new(session.ToClaim(), "Custom");

        SecurityTokenDescriptor token = new()
        {
            Subject = claimsIdentity,
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            NotBefore = DateTime.UtcNow,
            Expires = DateTime.UtcNow.AddMinutes(ExpirationTime),
            SigningCredentials = signingCredentials
        };

        return token;
    }
}
