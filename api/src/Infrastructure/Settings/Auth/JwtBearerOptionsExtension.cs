// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Settings.Auth;

internal sealed class JwtBearerOptionsExtension(IOptions<JwtBearerSetup> options) : IConfigureOptions<JwtBearerOptions>
{
    private readonly JwtBearerSetup _setup = options.Value;

    public void Configure(JwtBearerOptions options)
    {
        SymmetricSecurityKey symmetricSecurityKey = new(_setup.SecretKeyEncoded);

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _setup.Issuer,
            ValidateAudience = true,
            ValidAudience = _setup.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = symmetricSecurityKey,
            ClockSkew = TimeSpan.Zero
        };
    }
}
