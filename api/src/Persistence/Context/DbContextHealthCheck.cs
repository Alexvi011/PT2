// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Persistence.Context;

internal sealed class DbContextHealthCheck(
    IOptions<DbContextSetup> options,
    ILogger<DbContextHealthCheck> logger)
    : IHealthCheck
{
    private const string HealthyDescription = "Health Success Validation";

    private const string UnhealthyDescription = "Health Error Validation";

    private readonly DbContextSetup _setup = options.Value;

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        Dictionary<string, object> data = [];

        try
        {
            await using SqlConnection sqlConnection = new(_setup.ConnectionString);

            if (sqlConnection.State == ConnectionState.Closed)
                await sqlConnection.OpenAsync(cancellationToken);

            await using SqlCommand command = sqlConnection.CreateCommand();

            command.CommandText = "SELECT 1";

            await command.ExecuteScalarAsync(cancellationToken);

            data.Add("DB", "Connection State: Success");

            await sqlConnection.CloseAsync();
        }
        catch (Exception ex)
        {
            logger.LogWarning("Connection Failure | {Ex}", ex.Message);

            data.Add("DB", "Connection State: Failure");
        }

        bool isHealthy = !data.ContainsValue("Connection State: Failure");

        return isHealthy
            ? HealthCheckResult.Healthy(HealthyDescription, data)
            : HealthCheckResult.Unhealthy(UnhealthyDescription, data: data);
    }
}
