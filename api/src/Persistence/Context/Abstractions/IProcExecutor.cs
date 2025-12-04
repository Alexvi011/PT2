// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Persistence.Context.Abstractions;

internal interface IProcExecutor
{
    void SetProcedureParameters(string procedureName, params object[] values);

    void SetProcedureParameters(string procedureName, QueryFilter queryFilter, bool paginate);

    Task<ViGrid<T>> GetPaginatedItems<T>(CancellationToken cancellationToken) where T : class;

    Task<List<T>> GetItems<T>(CancellationToken cancellationToken);

    Task<T?> GetItem<T>(CancellationToken cancellationToken);

    Task<int> CreateItem(CancellationToken cancellationToken);

    Task<bool> UpdateItem(CancellationToken cancellationToken);

    Task<bool> DeleteItem(CancellationToken cancellationToken);

    Task<bool> ValidateData(CancellationToken cancellationToken);
}
