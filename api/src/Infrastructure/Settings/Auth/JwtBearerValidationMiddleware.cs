// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Domain.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Settings.Auth;

internal sealed class JwtBearerValidationMiddleware(RequestDelegate next, IOptions<JwtBearerSetup> options)
{
    private readonly JwtBearerSetup _jwtSettings = options.Value;

    public async Task InvokeAsync(HttpContext httpContext, IHttpContextAccessor contextAccessor)
    {
        string token = GetToken(httpContext);

        if (!string.IsNullOrWhiteSpace(token))
        {
            JwtSecurityTokenHandler securityHandler = new();

            SymmetricSecurityKey securityKey = new(_jwtSettings.SecretKeyEncoded);

            TokenValidationResult? validationResult = await securityHandler.ValidateTokenAsync(token, new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = _jwtSettings.Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey,
                ClockSkew = TimeSpan.Zero
            });

            if (validationResult is null || !validationResult.IsValid)
            {
                await Unauthenticated(httpContext);
                return;
            }

            JwtSecurityToken? tokenJwt = (JwtSecurityToken)validationResult.SecurityToken;

            ClaimsIdentity identity = new(tokenJwt.Claims, "Custom");
            ClaimsPrincipal principal = new(identity);

            contextAccessor.HttpContext = httpContext;
            contextAccessor.HttpContext.User = principal;
        }

        await next(httpContext);
    }

    private static string GetToken(HttpContext httpContext)
    {
        StringValues authorizationHeader = httpContext.Request.Headers.Authorization;

        string? authorization = authorizationHeader.FirstOrDefault();

        if (string.IsNullOrWhiteSpace(authorization))
            return string.Empty;

        const string authSchemeBearer = "Bearer ";

        bool isAuthSchemeValid = authorization.StartsWith(authSchemeBearer, StringComparison.InvariantCultureIgnoreCase);

        return isAuthSchemeValid ? authorization.Replace(authSchemeBearer, "", StringComparison.InvariantCultureIgnoreCase) : string.Empty;
    }

    private static async Task Unauthenticated(HttpContext httpContext)
    {
        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;

        ApiError error = ApiError.Authentication();

        ApiResponse<string> bodyResponse = ApiResponse.Failure<string>(error);

        await httpContext.Response.WriteAsJsonAsync(bodyResponse);
    }
}
