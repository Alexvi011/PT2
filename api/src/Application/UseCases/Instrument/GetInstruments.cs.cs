// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Instrument;
using Domain.Models.Instrument.Views;
using Domain.Shared.Filters;
using Domain.Shared.Views;

namespace Application.UseCases.Instrument;

public sealed class GetInstrumentsUseCase(string? sh, string? sc, SortDirectionKey sd, short pn, short ps) : IUseCase<ViGrid<ViInstrument>>
{
    public QueryFilter QueryFilter { get; } = new()
    {
        Search = sh,
        SortColumn = sc,
        SortDirection = sd,
        PageNumber = pn,
        PageSize = ps
    };
}

internal sealed class GetInstrumentsHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IInstrumentRepository> instrumentFactory)
    : IHandler<GetInstrumentsUseCase, ViGrid<ViInstrument>>
{
    public async Task<ApiResponse<ViGrid<ViInstrument>>> Handle(GetInstrumentsUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Corporates,
            FunctionKey.Read, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViGrid<ViInstrument>>(GlobalModelMessages.FeatureNotAllowed(InstrumentMessages.Model));

        IInstrumentRepository instrumentRepository = instrumentFactory(authentication.UserId);

        ViGrid<ViInstrument> data = await instrumentRepository.GetRecords(useCase.QueryFilter, cancellationToken);

        return ApiResponse.Success(data, InstrumentMessages.ReadSuccess);
    }
}
