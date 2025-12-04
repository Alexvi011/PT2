// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Session;
using Persistence.Context.Abstractions;

namespace Persistence.StoredProcedures.Models.Session;

internal sealed class SessionRepository(Func<int, IProcExecutor> procExecutorFactory) : ISessionRepository
{
    public async Task<ViSession?> LogIn(string username, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        IProcExecutor databaseProvider = procExecutorFactory(0);

        databaseProvider.SetProcedureParameters(ProcNames.SessionLogIn, username);

        return await databaseProvider.GetItem<ViSession>(cancellationToken);
    }
}
