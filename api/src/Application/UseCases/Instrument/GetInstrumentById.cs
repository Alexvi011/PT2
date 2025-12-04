// Sistema de Seguimiento a Procedimientos Jurídicos en Contrataciones Públicas
// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using Application.Abstractions.Auth;
using Domain.Models.Instrument;
using Domain.Models.Instrument.Views;

namespace Application.UseCases.Instrument;

public sealed class GetInstrumentByIdUseCase(int instrumentId) : IUseCase<ViInstrumentDetail>
{
    public int InstrumentId { get; } = instrumentId;
}

internal sealed class GetInstrumentByIdHandler(
    IAuthentication authentication,
    IAuthorization authorization,
    Func<int, IInstrumentRepository> instrumentFactory)
    : IHandler<GetInstrumentByIdUseCase, ViInstrumentDetail>
{
    public async Task<ApiResponse<ViInstrumentDetail>> Handle(GetInstrumentByIdUseCase useCase,
        CancellationToken cancellationToken)
    {
        bool isFeatureAllowed = await authorization.IsFeatureAllowed(authentication.ProfileId, ScreenKey.Corporates,
            FunctionKey.Detail, cancellationToken);

        if (!isFeatureAllowed)
            return ApiResponse.Failure<ViInstrumentDetail>(GlobalModelMessages.FeatureNotAllowed(InstrumentMessages.Model));

        IInstrumentRepository instrumentRepository = instrumentFactory(authentication.UserId);

        ViInstrumentDetail? data = await instrumentRepository.GetRecordById(useCase.InstrumentId, cancellationToken);

        return data is not null
        ? ApiResponse.Success(data, InstrumentMessages.DetailSuccess)
        : ApiResponse.Failure<ViInstrumentDetail>(InstrumentMessages.NotFound(useCase.InstrumentId));
    }
}
