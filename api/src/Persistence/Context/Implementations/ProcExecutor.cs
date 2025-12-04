// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Data;
using System.Globalization;
using Dapper;
using Domain.Shared.Filters;
using Domain.Shared.Views;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Persistence.Context.Abstractions;
using Persistence.StoredProcedures;

namespace Persistence.Context.Implementations;

internal sealed class ProcExecutor(
    IOptions<DbContextSetup> options,
    ILogger<ProcExecutor> logger)
    : IProcExecutor
{
    private readonly DbContextSetup _options = options.Value;

    public int UserActionId { get; set; }

    private string ProcedureName { get; set; } = string.Empty;

    private DynamicParameters ProcedureParams { get; set; } = new();

    #region definition

    public void SetProcedureParameters(string procedureName, params object[] values)
    {
        IProcBuilder procedureBuilder = ProcFactory.Create(UserActionId, procedureName, values);

        ProcedureName = procedureBuilder.Name;

        ProcedureParams = procedureBuilder.SetParameters();
    }

    public void SetProcedureParameters(string procedureName, QueryFilter queryFilter, bool paginate) => SetProcedureParameters(
        procedureName,
        queryFilter.Search ?? string.Empty,
        queryFilter.Sorting,
        queryFilter.PageNumber,
        queryFilter.PageSize,
        paginate);

    #endregion

    #region execution

    public async Task<ViGrid<T>> GetPaginatedItems<T>(CancellationToken cancellationToken) where T : class
    {
        await using SqlConnection db = new(_options.ConnectionString);

        try
        {
            if (db.State == ConnectionState.Closed)
                await db.OpenAsync(cancellationToken);

            IEnumerable<T> records = await db.QueryAsync<T>(
                sql: ProcedureName,
                param: ProcedureParams,
                commandType: CommandType.StoredProcedure,
                commandTimeout: _options.CommandTimeout
            );

            int total = ProcedureParams.Get<int>(ProcParams.TotalRecords);

            return new ViGrid<T>(records, total);
        }
        catch (Exception ex)
        {
            await WriteLogError(ex);

            return new ViGrid<T>();
        }
        finally
        {
            await db.CloseAsync();
        }
    }

    public async Task<List<T>> GetItems<T>(CancellationToken cancellationToken)
    {
        await using SqlConnection db = new(_options.ConnectionString);

        try
        {
            if (db.State == ConnectionState.Closed)
                await db.OpenAsync(cancellationToken);

            IEnumerable<T> records = await db.QueryAsync<T>(
                sql: ProcedureName,
                param: ProcedureParams,
                commandType: CommandType.StoredProcedure,
                commandTimeout: _options.CommandTimeout
            );

            return [.. records];
        }
        catch (Exception ex)
        {
            await WriteLogError(ex);

            return [];
        }
        finally
        {
            await db.CloseAsync();
        }
    }

    public async Task<T?> GetItem<T>(CancellationToken cancellationToken)
    {
        await using SqlConnection db = new(_options.ConnectionString);

        try
        {
            if (db.State == ConnectionState.Closed)
                await db.OpenAsync(cancellationToken);

            T? record = await db.QueryFirstOrDefaultAsync<T>(
                sql: ProcedureName,
                param: ProcedureParams,
                commandType: CommandType.StoredProcedure,
                commandTimeout: _options.CommandTimeout
            );

            return record;
        }
        catch (Exception ex)
        {
            await WriteLogError(ex);

            return default;
        }
        finally
        {
            await db.CloseAsync();
        }
    }

    public async Task<int> CreateItem(CancellationToken cancellationToken)
    {
        await using SqlConnection db = new(_options.ConnectionString);

        try
        {
            if (db.State == ConnectionState.Closed)
                await db.OpenAsync(cancellationToken);

            int recordId = await db.QueryFirstAsync<int>(
                sql: ProcedureName,
                param: ProcedureParams,
                commandType: CommandType.StoredProcedure,
                commandTimeout: _options.CommandTimeout
            );

            return recordId;
        }
        catch (Exception ex)
        {
            await WriteLogError(ex);

            return -1;
        }
        finally
        {
            await db.CloseAsync();
        }
    }

    public async Task<bool> UpdateItem(CancellationToken cancellationToken) => await Execute(cancellationToken);

    public async Task<bool> DeleteItem(CancellationToken cancellationToken) => await Execute(cancellationToken);

    public async Task<bool> ValidateData(CancellationToken cancellationToken) => await GetItem<bool>(cancellationToken);

    private async Task<bool> Execute(CancellationToken cancellationToken)
    {
        await using SqlConnection db = new(_options.ConnectionString);

        try
        {
            if (db.State == ConnectionState.Closed)
                await db.OpenAsync(cancellationToken);

            bool result = await db.ExecuteAsync(
                sql: ProcedureName,
                param: ProcedureParams,
                commandType: CommandType.StoredProcedure,
                commandTimeout: _options.CommandTimeout
            ) > 0;

            return result;
        }
        catch (Exception ex)
        {
            await WriteLogError(ex);

            return false;
        }
        finally
        {
            await db.CloseAsync();
        }
    }

    #endregion

    private async Task WriteLogError(Exception ex)
    {
        List<string> parameters = [];

        await Task.Run(() =>
        {
            foreach (string parameterName in ProcedureParams.ParameterNames)
            {
                if ($"@{parameterName}".Equals(ProcParams.TotalRecords))
                    continue;

                string value = ProcedureParams.Get<object>(parameterName).ToString() ?? string.Empty;

                string parameter = value.GetType().Name switch
                {
                    "String" => $"'{value}'",
                    "DateTime" => $"'{DateTime.Parse(value, new CultureInfo("es-MX")):yyyy-MM-dd HH:mm:ss)}'",
                    "Boolean" => bool.Parse(value) ? "1" : "0",
                    _ => value
                };

                parameters.Add(parameter);
            }

            logger.LogError(ex, "Error on query: EXEC {ProcedureName} {ProcedureParams}", ProcedureName, string.Join(", ", parameters));
        });
    }
}
