// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;

namespace Api.Settings.Health;

internal sealed class CorsOptionsExtension(IOptions<CorsSetup> options) : IConfigureOptions<CorsOptions>
{
    private readonly CorsSetup _setup = options.Value;

    public void Configure(CorsOptions options)
    {
        options.AddDefaultPolicy(policy =>
        {
            policy
                .WithOrigins(_setup.Origins)
                .WithMethods(_setup.Methods)
                .WithHeaders(_setup.Headers)
                .WithExposedHeaders(_setup.ExposedHeaders)
                .SetPreflightMaxAge(TimeSpan.FromSeconds(_setup.PreflightMaxAge));
        });
    }
}
