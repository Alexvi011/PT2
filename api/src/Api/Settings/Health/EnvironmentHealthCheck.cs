// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Api.Settings.Health;

internal sealed class EnvironmentHealthCheck(IHostEnvironment hostEnvironment) : IHealthCheck
{
    private const string HealthyDescription = "Health Success Validation";

    private const string UnhealthyDescription = "Health Error Validation";

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            Dictionary<string, object> data = await Task.Run(() => new Dictionary<string, object>
            {
                { "environment_name", hostEnvironment.EnvironmentName }
            }, cancellationToken);

            return HealthCheckResult.Healthy(HealthyDescription, data);
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(UnhealthyDescription, ex);
        }
    }
}
