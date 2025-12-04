// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Domain.Models.Access;
using Domain.Models.Home;
using Domain.Models.Instrument;
using Domain.Models.Litigation;
using Domain.Models.Profile;
using Domain.Models.Session;
using Domain.Models.User;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Persistence.Caching;
using Persistence.Context;
using Persistence.Context.Abstractions;
using Persistence.Context.Implementations;
using Persistence.StoredProcedures.Models.Access;
using Persistence.StoredProcedures.Models.Home;
using Persistence.StoredProcedures.Models.Instrument;
using Persistence.StoredProcedures.Models.Litigation;
using Persistence.StoredProcedures.Models.Profile;
using Persistence.StoredProcedures.Models.Session;
using Persistence.StoredProcedures.Models.User;

namespace Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection serviceCollection) =>
        serviceCollection
            .CachingSetup()
            .DbContextSetup()
            .RepositoriesSetup();

    private static IServiceCollection CachingSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddSingleton<ICacheProvider, CacheProvider>();

        return serviceCollection;
    }

    private static IServiceCollection DbContextSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddHealthChecks()
            .AddCheck<DbContextHealthCheck>("DataBase Health Check", HealthStatus.Unhealthy);

        const string sectionPath = nameof(DbContextSetup);

        serviceCollection
            .AddOptions<DbContextSetup>()
            .BindConfiguration(sectionPath)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        serviceCollection.AddTransient<ProcFactory>();

        serviceCollection.AddTransient<ProcExecutor>();

        serviceCollection.AddTransient<Func<int, IProcExecutor>>(services => userActionId =>
        {
            ProcExecutor repository = services.GetRequiredService<ProcExecutor>();

            repository.UserActionId = userActionId;

            return repository;
        });

        return serviceCollection;
    }

    private static IServiceCollection RepositoriesSetup(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddTransient<ISessionRepository, SessionRepository>();

        serviceCollection.AddTransient<IHomeRepository, HomeRepository>();

        #region profile

        serviceCollection.AddTransient<ProfileRepository>();

        serviceCollection.AddTransient<Func<int, IProfileRepository>>(services => userActionId =>
        {
            ProfileRepository repository = services.GetRequiredService<ProfileRepository>();

            repository.UserActionId = userActionId;

            return repository;
        });

        #endregion

        #region access

        serviceCollection.AddTransient<AccessRepository>();

        serviceCollection.AddTransient<Func<int, IAccessRepository>>(services => userActionId =>
        {
            AccessRepository repository = services.GetRequiredService<AccessRepository>();

            repository.UserActionId = userActionId;

            return repository;
        });

        #endregion

        #region user

        serviceCollection.AddTransient<UserRepository>();

        serviceCollection.AddTransient<Func<int, IUserRepository>>(services => userActionId =>
        {
            UserRepository repository = services.GetRequiredService<UserRepository>();

            repository.UserActionId = userActionId;

            return repository;
        });

        #endregion

        #region litigation

        serviceCollection.AddTransient<LitigationRepository>();

        serviceCollection.AddTransient<Func<int, ILitigationRepository>>(services => userActionId =>
        {
            LitigationRepository repository = services.GetRequiredService<LitigationRepository>();

            repository.UserActionId = userActionId;

            return repository;
        });

        #endregion

        #region instrument

        serviceCollection.AddTransient<InstrumentRepository>();

        serviceCollection.AddTransient<Func<int, IInstrumentRepository>>(services => userActionId =>
        {
            InstrumentRepository repository = services.GetRequiredService<InstrumentRepository>();

            repository.UserActionId = userActionId;

            return repository;
        });

        #endregion

        return serviceCollection;
    }
}
