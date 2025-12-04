// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Data;
using System.Globalization;
using System.Text;
using Dapper;

namespace Persistence.StoredProcedures;

internal class SharedProcBuilder
{
    protected DynamicParameters ProcedureParams { get; set; } = new() { RemoveUnused = true };

    protected void AddNVarcharParam(string parameterName, object? value)
    {
        string newValue = value == null ? string.Empty : ((string)value);

        if (newValue.Contains('\''))
        {
            StringBuilder stringBuilder = new(newValue);
            stringBuilder.Replace("'", "");
            newValue = stringBuilder.ToString();
        }

        ProcedureParams.Add(parameterName, newValue.Trim(), DbType.String, ParameterDirection.Input);
    }

    protected void AddIntParam(string parameterName, object? value)
    {
        _ = int.TryParse(value?.ToString(), out int newValue);

        ProcedureParams.Add(parameterName, newValue, DbType.Int32, ParameterDirection.Input);
    }

    protected void AddSmallIntParam(string parameterName, object? value)
    {
        _ = short.TryParse(value?.ToString(), out short newValue);

        ProcedureParams.Add(parameterName, newValue, DbType.Int16, ParameterDirection.Input);
    }

    protected void AddDecimalParam(string parameterName, object? value)
    {
        _ = decimal.TryParse(value?.ToString(), out decimal newValue);

        ProcedureParams.Add(parameterName, newValue, DbType.Decimal, ParameterDirection.Input);
    }

    protected void AddDateParam(string parameterName, object? value)
    {
        _ = DateOnly.TryParse(value?.ToString(), new CultureInfo("es-MX"), out DateOnly newValue);

        ProcedureParams.Add(parameterName, newValue, DbType.Date, ParameterDirection.Input);
    }

    protected void AddDateTimeParam(string parameterName, object? value)
    {
        _ = DateTime.TryParse(value?.ToString(), new CultureInfo("es-MX"), out DateTime newValue);

        ProcedureParams.Add(parameterName, newValue, DbType.DateTime2, ParameterDirection.Input);
    }

    protected void AddBooleanParam(string parameterName, object? value)
    {
        _ = bool.TryParse(value?.ToString(), out bool newValue);

        ProcedureParams.Add(parameterName, newValue, DbType.Boolean, ParameterDirection.Input);
    }

    protected void AddTotalRecordsParam() => ProcedureParams.Add(ProcParams.TotalRecords, 0, DbType.Int32, ParameterDirection.Output);

    protected void AddUserActionIdParam(int userActionId) => ProcedureParams.Add(ProcParams.UserActionId, userActionId,
        DbType.Int32, ParameterDirection.Input);
}
